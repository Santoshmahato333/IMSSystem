using AutoMapper;
using InventoryManagement.Application.DTOs.AuthDTOs;
using InventoryManagement.Application.DTOs.CommonDTOs;
using InventoryManagement.Application.DTOs.OrderDTOs;
using InventoryManagement.Application.DTOs.ProductDTOs;
using InventoryManagement.Application.DTOs.StockDTOs;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Mappings;

/// <summary>
/// AutoMapper profile for entity-DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.SupplierName, opt => opt.MapFrom(s => s.Supplier.Name));
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        
        // Category mappings
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();
        
        // Supplier mappings
        CreateMap<Supplier, SupplierDto>();
        CreateMap<CreateSupplierDto, Supplier>();
        
        // Customer mappings
        CreateMap<Customer, CustomerDto>();
        CreateMap<CreateCustomerDto, Customer>();
        
        // Warehouse mappings
        CreateMap<Warehouse, WarehouseDto>();
        CreateMap<CreateWarehouseDto, Warehouse>();
        
        // Stock mappings
        CreateMap<Stock, StockDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductSKU, opt => opt.MapFrom(s => s.Product.SKU))
            .ForMember(d => d.WarehouseName, opt => opt.MapFrom(s => s.Warehouse.Name));
        
        // Purchase Order mappings
        CreateMap<PurchaseOrder, PurchaseOrderDto>()
            .ForMember(d => d.SupplierName, opt => opt.MapFrom(s => s.Supplier.Name));
        CreateMap<CreatePurchaseOrderDto, PurchaseOrder>();
        
        CreateMap<PurchaseOrderItem, PurchaseOrderItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name));
        CreateMap<CreatePurchaseOrderItemDto, PurchaseOrderItem>();
        
        // Sales Order mappings
        CreateMap<SalesOrder, SalesOrderDto>()
            .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.Customer.Name));
        CreateMap<CreateSalesOrderDto, SalesOrder>();
        
        CreateMap<SalesOrderItem, SalesOrderItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name));
        CreateMap<CreateSalesOrderItemDto, SalesOrderItem>();
    }
}
