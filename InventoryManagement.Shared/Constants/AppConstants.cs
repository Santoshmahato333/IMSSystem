namespace InventoryManagement.Shared.Constants;

/// <summary>
/// Application-wide constants
/// </summary>
public static class AppConstants
{
    public const string DateFormat = "yyyy-MM-dd";
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int DefaultLowStockThreshold = 10;
    
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Staff = "Staff";
    }
    
    public static class Claims
    {
        public const string UserId = "uid";
        public const string Email = "email";
        public const string Role = "role";
    }
}
