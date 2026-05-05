using InventoryManagement.Application.DTOs.ProductDTOs;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.Application.Interfaces;

/// <summary>
/// Product service interface
/// </summary>
public interface IProductService
{
    Task<OperationResult<PagedResult<ProductDto>>> GetAllProductsAsync(int pageNumber, int pageSize, string? searchTerm = null);
    Task<OperationResult<ProductDto>> GetProductByIdAsync(int id);
    Task<OperationResult<ProductDto>> CreateProductAsync(CreateProductDto dto);
    Task<OperationResult> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<OperationResult> DeleteProductAsync(int id);
    Task<OperationResult<List<ProductDto>>> GetLowStockProductsAsync();
}
