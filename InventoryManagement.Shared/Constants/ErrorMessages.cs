namespace InventoryManagement.Shared.Constants;

/// <summary>
/// Standardized error messages
/// </summary>
public static class ErrorMessages
{
    public const string NotFound = "{0} with ID {1} not found.";
    public const string AlreadyExists = "{0} already exists.";
    public const string InvalidOperation = "Invalid operation: {0}";
    public const string ValidationFailed = "Validation failed: {0}";
    public const string Unauthorized = "You are not authorized to perform this action.";
    public const string InsufficientStock = "Insufficient stock available for product {0}.";
    public const string InvalidStatus = "Invalid status transition from {0} to {1}.";
    public const string DuplicateSKU = "Product with SKU {0} already exists.";
}
