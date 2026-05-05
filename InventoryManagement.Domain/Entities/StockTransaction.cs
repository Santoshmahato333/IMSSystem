using InventoryManagement.Domain.Common;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

/// <summary>
/// Stock Transaction entity for tracking all inventory movements
/// </summary>
public class StockTransaction : BaseEntity
{
    public int ProductId { get; set; }
    public int? WarehouseId { get; set; }
    public StockTransactionType TransactionType { get; set; }
    public int Quantity { get; set; }
    public string? Reference { get; set; } // PO#, SO#, etc.
    public string? Reason { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Product Product { get; set; } = null!;
    public virtual Warehouse? Warehouse { get; set; }
}
