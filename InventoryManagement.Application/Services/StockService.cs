using AutoMapper;
using InventoryManagement.Application.DTOs.StockDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class StockService : IStockService
{
    private readonly InventoryDbContext _context;
    private readonly IMapper _mapper;
    
    public StockService(InventoryDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<OperationResult<List<StockDto>>> GetStockByProductIdAsync(int productId)
    {
        try
        {
            var stocks = await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Where(s => s.ProductId == productId)
                .ToListAsync();
                
            var dtos = _mapper.Map<List<StockDto>>(stocks);
            return OperationResult<List<StockDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<List<StockDto>>.FailureResult($"Error retrieving stock: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<List<StockDto>>> GetStockByWarehouseIdAsync(int warehouseId)
    {
        try
        {
            var stocks = await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Where(s => s.WarehouseId == warehouseId)
                .ToListAsync();
                
            var dtos = _mapper.Map<List<StockDto>>(stocks);
            return OperationResult<List<StockDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<List<StockDto>>.FailureResult($"Error retrieving stock: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> AdjustStockAsync(StockAdjustmentDto dto, string performedBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == dto.ProductId && s.WarehouseId == dto.WarehouseId);
                
            if (stock == null)
            {
                // Create new stock entry
                stock = new Stock
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.WarehouseId,
                    Quantity = dto.Quantity
                };
                _context.Stocks.Add(stock);
            }
            else
            {
                stock.Quantity += dto.Quantity;
            }
            
            // Log transaction
            var transaction_log = new StockTransaction
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                TransactionType = dto.Quantity > 0 ? StockTransactionType.Add : StockTransactionType.Remove,
                Quantity = Math.Abs(dto.Quantity),
                Reason = dto.Reason,
                PerformedBy = performedBy
            };
            _context.StockTransactions.Add(transaction_log);
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return OperationResult.SuccessResult("Stock adjusted successfully");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult.FailureResult($"Error adjusting stock: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> TransferStockAsync(StockTransferDto dto, string performedBy)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Check source stock
            var sourceStock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == dto.ProductId && s.WarehouseId == dto.FromWarehouseId);
                
            if (sourceStock == null || sourceStock.Quantity < dto.Quantity)
                return OperationResult.FailureResult("Insufficient stock in source warehouse");
                
            // Reduce from source
            sourceStock.Quantity -= dto.Quantity;
            
            // Add to destination
            var destStock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == dto.ProductId && s.WarehouseId == dto.ToWarehouseId);
                
            if (destStock == null)
            {
                destStock = new Stock
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.ToWarehouseId,
                    Quantity = dto.Quantity
                };
                _context.Stocks.Add(destStock);
            }
            else
            {
                destStock.Quantity += dto.Quantity;
            }
            
            // Log transfer
            var transferLog = new StockTransaction
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.FromWarehouseId,
                TransactionType = StockTransactionType.Transfer,
                Quantity = dto.Quantity,
                Reference = $"Transfer to Warehouse {dto.ToWarehouseId}",
                Reason = dto.Reason,
                PerformedBy = performedBy
            };
            _context.StockTransactions.Add(transferLog);
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return OperationResult.SuccessResult("Stock transferred successfully");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult.FailureResult($"Error transferring stock: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<List<LowStockReportDto>>> GetLowStockReportAsync()
    {
        try
        {
            var lowStockItems = await _context.Stocks
                .Include(s => s.Product)
                .Where(s => s.Quantity <= (s.ReorderLevel ?? 10))
                .GroupBy(s => s.Product)
                .Select(g => new LowStockReportDto
                {
                    ProductId = g.Key.Id,
                    ProductName = g.Key.Name,
                    SKU = g.Key.SKU,
                    CurrentQuantity = g.Sum(s => s.Quantity),
                    ThresholdLevel = g.Key.LowStockThreshold ?? 10,
                    QuantityNeeded = (g.Key.LowStockThreshold ?? 10) - g.Sum(s => s.Quantity)
                })
                .ToListAsync();
                
            return OperationResult<List<LowStockReportDto>>.SuccessResult(lowStockItems);
        }
        catch (Exception ex)
        {
            return OperationResult<List<LowStockReportDto>>.FailureResult($"Error generating report: {ex.Message}");
        }
    }
}
