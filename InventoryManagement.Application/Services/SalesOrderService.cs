using AutoMapper;
using InventoryManagement.Application.DTOs.OrderDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Shared.Extensions;
using InventoryManagement.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class SalesOrderService : ISalesOrderService
{
    private readonly InventoryDbContext _context;
    private readonly IMapper _mapper;
    
    public SalesOrderService(InventoryDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<OperationResult<PagedResult<SalesOrderDto>>> GetAllSalesOrdersAsync(int pageNumber, int pageSize)
    {
        try
        {
            var query = _context.SalesOrders
                .Include(so => so.Customer)
                .Include(so => so.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(so => so.OrderDate);
                
            var totalCount = await query.CountAsync();
            var items = await query.Paginate(pageNumber, pageSize).ToListAsync();
            var dtos = _mapper.Map<List<SalesOrderDto>>(items);
            
            return OperationResult<PagedResult<SalesOrderDto>>.SuccessResult(new PagedResult<SalesOrderDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResult<SalesOrderDto>>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<SalesOrderDto>> GetSalesOrderByIdAsync(int id)
    {
        try
        {
            var order = await _context.SalesOrders
                .Include(so => so.Customer)
                .Include(so => so.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(so => so.Id == id);
                
            if (order == null)
                return OperationResult<SalesOrderDto>.FailureResult("Sales order not found");
                
            var dto = _mapper.Map<SalesOrderDto>(order);
            return OperationResult<SalesOrderDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<SalesOrderDto>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<SalesOrderDto>> CreateSalesOrderAsync(CreateSalesOrderDto dto, string createdBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new SalesOrder
            {
                CustomerId = dto.CustomerId,
                Notes = dto.Notes,
                CreatedBy = createdBy,
                Status = OrderStatus.Pending
            };
            
            decimal totalAmount = 0;
            foreach (var itemDto in dto.Items)
            {
                var item = new SalesOrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice
                };
                order.Items.Add(item);
                totalAmount += itemDto.Quantity * itemDto.UnitPrice;
            }
            
            order.TotalAmount = totalAmount;
            _context.SalesOrders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return await GetSalesOrderByIdAsync(order.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult<SalesOrderDto>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> ApproveSalesOrderAsync(int id, string approvedBy)
    {
        try
        {
            var order = await _context.SalesOrders
                .Include(so => so.Items)
                .FirstOrDefaultAsync(so => so.Id == id);
                
            if (order == null)
                return OperationResult.FailureResult("Sales order not found");
                
            if (order.Status != OrderStatus.Pending)
                return OperationResult.FailureResult("Only pending orders can be approved");
                
            // Check stock availability
            foreach (var item in order.Items)
            {
                var totalStock = await _context.Stocks
                    .Where(s => s.ProductId == item.ProductId)
                    .SumAsync(s => s.Quantity);
                    
                if (totalStock < item.Quantity)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    return OperationResult.FailureResult($"Insufficient stock for product: {product?.Name}");
                }
            }
            
            order.Status = OrderStatus.Approved;
            order.UpdatedBy = approvedBy;
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Sales order approved");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> CompleteSalesOrderAsync(int id, int warehouseId, string completedBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.SalesOrders
                .Include(so => so.Items)
                .FirstOrDefaultAsync(so => so.Id == id);
                
            if (order == null)
                return OperationResult.FailureResult("Sales order not found");
                
            if (order.Status != OrderStatus.Approved)
                return OperationResult.FailureResult("Only approved orders can be completed");
                
            // Reduce stock for each item
            foreach (var item in order.Items)
            {
                var stock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ProductId == item.ProductId && s.WarehouseId == warehouseId);
                    
                if (stock == null || stock.Quantity < item.Quantity)
                    return OperationResult.FailureResult($"Insufficient stock in warehouse");
                    
                stock.Quantity -= item.Quantity;
                
                // Log transaction
                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = item.ProductId,
                    WarehouseId = warehouseId,
                    TransactionType = StockTransactionType.Remove,
                    Quantity = item.Quantity,
                    Reference = $"SO#{id}",
                    PerformedBy = completedBy
                });
            }
            
            order.Status = OrderStatus.Completed;
            order.UpdatedBy = completedBy;
            order.InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{id:D6}";
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return OperationResult.SuccessResult("Sales order completed");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> CancelSalesOrderAsync(int id)
    {
        try
        {
            var order = await _context.SalesOrders.FindAsync(id);
            if (order == null)
                return OperationResult.FailureResult("Sales order not found");
                
            if (order.Status == OrderStatus.Completed)
                return OperationResult.FailureResult("Cannot cancel completed orders");
                
            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Sales order cancelled");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<string>> GenerateInvoiceAsync(int id)
    {
        try
        {
            var order = await _context.SalesOrders
                .Include(so => so.Customer)
                .Include(so => so.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(so => so.Id == id);
                
            if (order == null)
                return OperationResult<string>.FailureResult("Sales order not found");
                
            if (order.Status != OrderStatus.Completed)
                return OperationResult<string>.FailureResult("Only completed orders can have invoices");
                
            // Generate simple invoice (in production, use a proper invoice generation library)
            var invoice = $"INVOICE: {order.InvoiceNumber}\n";
            invoice += $"Date: {order.OrderDate:yyyy-MM-dd}\n";
            invoice += $"Customer: {order.Customer.Name}\n\n";
            invoice += "Items:\n";
            
            foreach (var item in order.Items)
            {
                invoice += $"- {item.Product.Name}: {item.Quantity} x ${item.UnitPrice} = ${item.TotalPrice}\n";
            }
            
            invoice += $"\nTotal: ${order.TotalAmount}";
            
            return OperationResult<string>.SuccessResult(invoice);
        }
        catch (Exception ex)
        {
            return OperationResult<string>.FailureResult($"Error: {ex.Message}");
        }
    }
}
