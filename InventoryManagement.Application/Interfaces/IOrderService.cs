using InventoryManagement.Application.DTOs.OrderDTOs;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.Application.Interfaces;

public interface IPurchaseOrderService
{
    Task<OperationResult<PagedResult<PurchaseOrderDto>>> GetAllPurchaseOrdersAsync(int pageNumber, int pageSize);
    Task<OperationResult<PurchaseOrderDto>> GetPurchaseOrderByIdAsync(int id);
    Task<OperationResult<PurchaseOrderDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderDto dto, string createdBy);
    Task<OperationResult> ApprovePurchaseOrderAsync(int id, string approvedBy);
    Task<OperationResult> CompletePurchaseOrderAsync(int id, int warehouseId, string completedBy);
    Task<OperationResult> CancelPurchaseOrderAsync(int id);
}

public interface ISalesOrderService
{
    Task<OperationResult<PagedResult<SalesOrderDto>>> GetAllSalesOrdersAsync(int pageNumber, int pageSize);
    Task<OperationResult<SalesOrderDto>> GetSalesOrderByIdAsync(int id);
    Task<OperationResult<SalesOrderDto>> CreateSalesOrderAsync(CreateSalesOrderDto dto, string createdBy);
    Task<OperationResult> ApproveSalesOrderAsync(int id, string approvedBy);
    Task<OperationResult> CompleteSalesOrderAsync(int id, int warehouseId, string completedBy);
    Task<OperationResult> CancelSalesOrderAsync(int id);
    Task<OperationResult<string>> GenerateInvoiceAsync(int id);
}
