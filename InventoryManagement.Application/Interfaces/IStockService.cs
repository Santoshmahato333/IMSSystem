using InventoryManagement.Application.DTOs.StockDTOs;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.Application.Interfaces;

public interface IStockService
{
    Task<OperationResult<List<StockDto>>> GetStockByProductIdAsync(int productId);
    Task<OperationResult<List<StockDto>>> GetStockByWarehouseIdAsync(int warehouseId);
    Task<OperationResult> AdjustStockAsync(StockAdjustmentDto dto, string performedBy);
    Task<OperationResult> TransferStockAsync(StockTransferDto dto, string performedBy);
    Task<OperationResult<List<LowStockReportDto>>> GetLowStockReportAsync();
}
