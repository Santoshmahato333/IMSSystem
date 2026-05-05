namespace InventoryManagement.Domain.Enums;

/// <summary>
/// Purchase and Sales Order Status
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Approved = 1,
    Completed = 2,
    Cancelled = 3
}

/// <summary>
/// User roles for authorization
/// </summary>
public enum UserRole
{
    Staff = 0,
    Manager = 1,
    Admin = 2
}

/// <summary>
/// Stock transaction types for tracking inventory movements
/// </summary>
public enum StockTransactionType
{
    Add = 0,
    Remove = 1,
    Transfer = 2,
    Adjustment = 3
}
