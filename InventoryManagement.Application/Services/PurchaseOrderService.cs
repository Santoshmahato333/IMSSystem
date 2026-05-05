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

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly InventoryDbContext _context;
    private readonly IMapper _mapper;
    
    public PurchaseOrderService(InventoryDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<OperationResult<PagedResult<PurchaseOrderDto>>> GetAllPurchaseOrdersAsync(int pageNumber, int pageSize)
    {
        try
        {
            var query = _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(po => po.OrderDate);
                
            var totalCount = await query.CountAsync();
            var items = await query.Paginate(pageNumber, pageSize).ToListAsync();
            var dtos = _mapper.Map<List<PurchaseOrderDto>>(items);
            
            return OperationResult<PagedResult<PurchaseOrderDto>>.SuccessResult(new PagedResult<PurchaseOrderDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResult<PurchaseOrderDto>>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<PurchaseOrderDto>> GetPurchaseOrderByIdAsync(int id)
    {
        try
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(po => po.Id == id);
                
            if (order == null)
                return OperationResult<PurchaseOrderDto>.FailureResult("Purchase order not found");
                
            var dto = _mapper.Map<PurchaseOrderDto>(order);
            return OperationResult<PurchaseOrderDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<PurchaseOrderDto>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<PurchaseOrderDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderDto dto, string createdBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new PurchaseOrder
            {
                SupplierId = dto.SupplierId,
                Notes = dto.Notes,
                CreatedBy = createdBy,
                Status = OrderStatus.Pending
            };
            
            decimal totalAmount = 0;
            foreach (var itemDto in dto.Items)
            {
                var item = new PurchaseOrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice
                };
                order.Items.Add(item);
                totalAmount += itemDto.Quantity * itemDto.UnitPrice;
            }
            
            order.TotalAmount = totalAmount;
            _context.PurchaseOrders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return await GetPurchaseOrderByIdAsync(order.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult<PurchaseOrderDto>.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> ApprovePurchaseOrderAsync(int id, string approvedBy)
    {
        try
        {
            var order = await _context.PurchaseOrders.FindAsync(id);
            if (order == null)
                return OperationResult.FailureResult("Purchase order not found");
                
            if (order.Status != OrderStatus.Pending)
                return OperationResult.FailureResult("Only pending orders can be approved");
                
            order.Status = OrderStatus.Approved;
            order.UpdatedBy = approvedBy;
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Purchase order approved");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> CompletePurchaseOrderAsync(int id, int warehouseId, string completedBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefaultAsync(po => po.Id == id);
                
            if (order == null)
                return OperationResult.FailureResult("Purchase order not found");
                
            if (order.Status != OrderStatus.Approved)
                return OperationResult.FailureResult("Only approved orders can be completed");
                
            // Add stock for each item
            foreach (var item in order.Items)
            {
                var stock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ProductId == item.ProductId && s.WarehouseId == warehouseId);
                    
                if (stock == null)
                {
                    stock = new Stock
                    {
                        ProductId = item.ProductId,
                        WarehouseId = warehouseId,
                        Quantity = item.Quantity
                    };
                    _context.Stocks.Add(stock);
                }
                else
                {
                    stock.Quantity += item.Quantity;
                }
                
                // Log transaction
                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = item.ProductId,
                    WarehouseId = warehouseId,
                    TransactionType = StockTransactionType.Add,
                    Quantity = item.Quantity,
                    Reference = $"PO#{id}",
                    PerformedBy = completedBy
                });
            }
            
            order.Status = OrderStatus.Completed;
            order.UpdatedBy = completedBy;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return OperationResult.SuccessResult("Purchase order completed");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> CancelPurchaseOrderAsync(int id)
    {
        try
        {
            var order = await _context.PurchaseOrders.FindAsync(id);
            if (order == null)
                return OperationResult.FailureResult("Purchase order not found");
                
            if (order.Status == OrderStatus.Completed)
                return OperationResult.FailureResult("Cannot cancel completed orders");
                
            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Purchase order cancelled");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error: {ex.Message}");
        }
    }
}
