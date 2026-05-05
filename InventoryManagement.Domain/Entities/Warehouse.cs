using InventoryManagement.Domain.Common;

namespace InventoryManagement.Domain.Entities;

/// <summary>
/// Warehouse entity for storage locations
/// </summary>
public class Warehouse : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    
    // Navigation properties
    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
