using AutoMapper;
using InventoryManagement.Application.DTOs.ProductDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Shared.Extensions;
using InventoryManagement.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class ProductService : IProductService
{
    private readonly InventoryDbContext _context;
    private readonly IMapper _mapper;
    
    public ProductService(InventoryDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<OperationResult<PagedResult<ProductDto>>> GetAllProductsAsync(int pageNumber, int pageSize, string? searchTerm = null)
    {
        try
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsQueryable();
                
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) || p.SKU.Contains(searchTerm));
            }
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Paginate(pageNumber, pageSize)
                .ToListAsync();
                
            var dtos = _mapper.Map<List<ProductDto>>(items);
            
            var result = new PagedResult<ProductDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            
            return OperationResult<PagedResult<ProductDto>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResult<ProductDto>>.FailureResult($"Error retrieving products: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<ProductDto>> GetProductByIdAsync(int id)
    {
        try
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);
                
            if (product == null)
                return OperationResult<ProductDto>.FailureResult($"Product with ID {id} not found");
                
            var dto = _mapper.Map<ProductDto>(product);
            return OperationResult<ProductDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<ProductDto>.FailureResult($"Error retrieving product: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<ProductDto>> CreateProductAsync(CreateProductDto dto)
    {
        try
        {
            // Check for duplicate SKU
            if (await _context.Products.AnyAsync(p => p.SKU == dto.SKU))
                return OperationResult<ProductDto>.FailureResult($"Product with SKU {dto.SKU} already exists");
                
            var product = _mapper.Map<Product>(dto);
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            
            var createdProduct = await GetProductByIdAsync(product.Id);
            return createdProduct;
        }
        catch (Exception ex)
        {
            return OperationResult<ProductDto>.FailureResult($"Error creating product: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return OperationResult.FailureResult($"Product with ID {id} not found");
                
            _mapper.Map(dto, product);
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Product updated successfully");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error updating product: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> DeleteProductAsync(int id)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return OperationResult.FailureResult($"Product with ID {id} not found");
                
            _context.Products.Remove(product); // Soft delete handled by DbContext
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Product deleted successfully");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Error deleting product: {ex.Message}");
        }
    }
    
    public async Task<OperationResult<List<ProductDto>>> GetLowStockProductsAsync()
    {
        try
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Quantity <= (p.LowStockThreshold ?? 10))
                .ToListAsync();
                
            var dtos = _mapper.Map<List<ProductDto>>(products);
            return OperationResult<List<ProductDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<List<ProductDto>>.FailureResult($"Error retrieving low stock products: {ex.Message}");
        }
    }
}
