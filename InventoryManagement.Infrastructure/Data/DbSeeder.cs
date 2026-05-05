using InventoryManagement.Domain.Entities;
using InventoryManagement.Shared.Helpers;

namespace InventoryManagement.Infrastructure.Data;

/// <summary>
/// Database seeder for initial data
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(InventoryDbContext context)
    {
        // Seed Categories
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new() { Name = "Electronics", Description = "Electronic devices and accessories" },
                new() { Name = "Furniture", Description = "Office and home furniture" },
                new() { Name = "Stationery", Description = "Office supplies and stationery items" },
                new() { Name = "Hardware", Description = "Computer hardware and components" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
        
        // Seed Suppliers
        if (!context.Suppliers.Any())
        {
            var suppliers = new List<Supplier>
            {
                new() { Name = "Tech Supplies Inc.", Email = "contact@techsupplies.com", Phone = "+1-555-0101", Address = "123 Tech Street, Silicon Valley, CA" },
                new() { Name = "Office Depot", Email = "sales@officedepot.com", Phone = "+1-555-0102", Address = "456 Office Ave, New York, NY" },
                new() { Name = "Global Electronics", Email = "info@globalelectronics.com", Phone = "+1-555-0103", Address = "789 Electronics Blvd, Austin, TX" }
            };
            await context.Suppliers.AddRangeAsync(suppliers);
            await context.SaveChangesAsync();
        }
        
        // Seed Warehouses
        if (!context.Warehouses.Any())
        {
            var warehouses = new List<Warehouse>
            {
                new() { Name = "Main Warehouse", Location = "1000 Industrial Park, Los Angeles, CA" },
                new() { Name = "East Coast Depot", Location = "2000 Harbor Drive, Boston, MA" },
                new() { Name = "Midwest Distribution", Location = "3000 Logistics Way, Chicago, IL" }
            };
            await context.Warehouses.AddRangeAsync(warehouses);
            await context.SaveChangesAsync();
        }
        
        // Seed Products
        if (!context.Products.Any())
        {
            var category = context.Categories.First();
            var supplier = context.Suppliers.First();
            
            var products = new List<Product>
            {
                new() { Name = "Laptop Dell XPS 15", SKU = "DELL-XPS15-001", Price = 1299.99m, Quantity = 50, CategoryId = category.Id, SupplierId = supplier.Id, Description = "High-performance laptop" },
                new() { Name = "Wireless Mouse", SKU = "MOUSE-WLS-001", Price = 29.99m, Quantity = 200, CategoryId = category.Id, SupplierId = supplier.Id, Description = "Ergonomic wireless mouse" },
                new() { Name = "USB-C Hub", SKU = "HUB-USBC-001", Price = 49.99m, Quantity = 150, CategoryId = category.Id, SupplierId = supplier.Id, Description = "7-port USB-C hub" }
            };
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
        
        // Seed Customers
        if (!context.Customers.Any())
        {
            var customers = new List<Customer>
            {
                new() { Name = "ABC Corporation", Email = "purchasing@abc corp.com", Phone = "+1-555-1001", Address = "100 Business Plaza, San Francisco, CA" },
                new() { Name = "XYZ Enterprises", Email = "orders@xyzent.com", Phone = "+1-555-1002", Address = "200 Commerce Street, Seattle, WA" }
            };
            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
        }
        
        // Seed Admin User
        if (!context.Users.Any())
        {
            var adminUser = new User
            {
                Name = "System Administrator",
                Email = "admin@imsystem.com",
                PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                Role = Domain.Enums.UserRole.Admin,
                IsActive = true
            };
            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}
