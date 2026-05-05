# Inventory Management System

A comprehensive Inventory Management System built with **.NET 6**, **Entity Framework Core**, and **Clean Architecture** principles.

## Features

✅ **Product Management** - CRUD operations with SKU tracking  
✅ **Category & Supplier Management** - Organize products efficiently  
✅ **Multi-Warehouse Support** - Track stock across multiple locations  
✅ **Purchase Orders** - Complete procurement workflow (Pending → Approved → Completed)  
✅ **Sales Orders** - Order processing with automatic stock deduction  
✅ **Stock Management** - Adjustments, transfers, and real-time tracking  
✅ **Low Stock Alerts** - Automatic notifications for reorder levels  
✅ **Inventory Reports** - Low stock reports and valuation  
✅ **User Management** - Role-based access control (Admin, Manager, Staff)  
✅ **Audit Trail** - Complete transaction history  
✅ **JWT Authentication** - Secure API access  
✅ **Swagger Documentation** - Interactive API documentation  

## Architecture

The project follows **Clean Architecture** with clear separation of concerns:

```
InventoryManagement.sln
├── InventoryManagement.Domain        # Core business entities and enums
├── InventoryManagement.Infrastructure # EF Core, DbContext, Repositories
├── InventoryManagement.Application    # Business logic, Services, DTOs
├── InventoryManagement.API           # REST API Controllers, Middleware
├── InventoryManagement.Shared        # Common utilities and helpers
└── InventoryManagement.Tests         # Unit and integration tests
```

## Tech Stack

- **.NET 6.0** - Framework
- **Entity Framework Core 6.0** - ORM
- **SQL Server / LocalDB** - Database
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Serilog** - Logging
- **Swagger/OpenAPI** - API documentation
- **JWT Bearer** - Authentication
- **xUnit** - Testing framework

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later
- SQL Server or LocalDB
- Visual Studio 2022 or VS Code

## Getting Started

### 1. Clone the repository
```bash
git clone <repository-url>
cd IMSSystem
```

### 2. Configure Database Connection
Update the connection string in `InventoryManagement.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InventoryManagementDb;Trusted_Connection=true"
  }
}
```

### 3. Run Database Migrations
```bash
cd InventoryManagement.API
dotnet ef database update --project ../InventoryManagement.Infrastructure
```

Or the migrations will run automatically on first API startup.

### 4. Run the Application
```bash
dotnet run --project InventoryManagement.API
```

The API will start at: `https://localhost:7xxx` (exact port shown in console)

### 5. Access Swagger UI
Navigate to `https://localhost:7xxx` in your browser to access the interactive API documentation.

## Default Credentials

After seeding, use these credentials to login:

- **Email:** admin@imsystem.com
- **Password:** Admin@123
- **Role:** Admin

## API Endpoints

### Authentication
- `POST /api/v1/auth/login` - Login and get JWT token
- `POST /api/v1/auth/register` - Register new user (Admin only)
- `POST /api/v1/auth/change-password` - Change password

### Products
- `GET /api/v1/products` - Get all products (paginated, searchable)
- `GET /api/v1/products/{id}` - Get product by ID
- `POST /api/v1/products` - Create product (Admin/Manager)
- `PUT /api/v1/products/{id}` - Update product (Admin/Manager)
- `DELETE /api/v1/products/{id}` - Delete product (Admin)
- `GET /api/v1/products/low-stock` - Get low stock products

### Stock Management
- `GET /api/v1/stock/product/{productId}` - Get stock by product
- `GET /api/v1/stock/warehouse/{warehouseId}` - Get stock by warehouse
- `POST /api/v1/stock/adjust` - Adjust stock levels (Admin/Manager)
- `POST /api/v1/stock/transfer` - Transfer stock between warehouses (Admin/Manager)
- `GET /api/v1/stock/low-stock-report` - Get low stock report

### Purchase Orders
- `GET /api/v1/purchaseorders` - Get all purchase orders
- `GET /api/v1/purchaseorders/{id}` - Get purchase order by ID
- `POST /api/v1/purchaseorders` - Create purchase order (Admin/Manager)
- `POST /api/v1/purchaseorders/{id}/approve` - Approve order (Admin/Manager)
- `POST /api/v1/purchaseorders/{id}/complete?warehouseId=1` - Complete and add stock (Admin/Manager)
- `POST /api/v1/purchaseorders/{id}/cancel` - Cancel order (Admin/Manager)

### Sales Orders
- `GET /api/v1/salesorders` - Get all sales orders
- `GET /api/v1/salesorders/{id}` - Get sales order by ID
- `POST /api/v1/salesorders` - Create sales order
- `POST /api/v1/salesorders/{id}/approve` - Approve order (Admin/Manager)
- `POST /api/v1/salesorders/{id}/complete?warehouseId=1` - Complete and reduce stock (Admin/Manager)
- `POST /api/v1/salesorders/{id}/cancel` - Cancel order (Admin/Manager)
- `GET /api/v1/salesorders/{id}/invoice` - Generate invoice

## Project Structure

### Domain Layer
Contains core business entities, enums, and interfaces. No dependencies on other layers.

**Key Entities:**
- Product, Category, Supplier, Customer
- Warehouse, Stock, StockTransaction
- PurchaseOrder, SalesOrder (with items)
- User, AuditLog

### Infrastructure Layer
Implements data access using Entity Framework Core.

**Key Components:**
- `InventoryDbContext` - Main database context
- Entity Configurations (Fluent API)
- Generic Repository pattern
- Unit of Work pattern
- Database seeding

### Application Layer
Contains business logic, DTOs, and service interfaces.

**Key Services:**
- `ProductService` - Product management
- `StockService` - Stock operations
- `PurchaseOrderService` - Purchase workflow
- `SalesOrderService` - Sales workflow
- `AuthService` - Authentication

### API Layer
RESTful API controllers and middleware.

**Key Features:**
- JWT Authentication
- Role-based authorization
- Global exception handling
- Swagger documentation
- CORS configuration

## Database Schema

Key relationships:
- Product → Category (Many-to-One)
- Product → Supplier (Many-to-One)
- Stock → Product & Warehouse (Many-to-One each)
- PurchaseOrder → Supplier (Many-to-One)
- PurchaseOrder → PurchaseOrderItems (One-to-Many)
- SalesOrder → Customer (Many-to-One)
- SalesOrder → SalesOrderItems (One-to-Many)

## Testing

Run all tests:
```bash
dotnet test
```

## Workflows

### Purchase Order Workflow
1. Create purchase order (Pending)
2. Approve purchase order (Approved)
3. Receive goods and complete order (Completed) - Stock automatically added
4. Can cancel before completion (Cancelled)

### Sales Order Workflow
1. Create sales order (Pending)
2. Approve after stock check (Approved)
3. Complete order and ship (Completed) - Stock automatically deducted
4. Invoice generated with unique number
5. Can cancel before completion (Cancelled)

### Stock Management
- **Adjustment**: Add or remove stock with reason
- **Transfer**: Move stock between warehouses
- **Transaction Log**: All stock movements tracked
- **Low Stock Alerts**: Products below threshold reported

## Security

- **JWT Authentication**: Secure token-based authentication
- **Role-Based Access**: Admin, Manager, Staff roles
- **Password Hashing**: PBKDF2 with salt
- **Soft Delete**: Entities marked as deleted, not removed
- **Audit Trail**: Track who did what and when

## Logging

Logs are written to:
- Console (Development)
- `logs/inventory-log-{Date}.txt` (Rolling daily logs)

## Contributing

1. Create a feature branch
2. Make your changes
3. Write tests
4. Submit pull request

## License

MIT License

## Support

For issues or questions, please create an issue in the repository.

---

**Built with ❤️ using .NET 6 and Clean Architecture**
