using InventoryManagement.Application.DTOs.ProductDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }
    
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null)
    {
        var result = await _productService.GetAllProductsAsync(pageNumber, pageSize, searchTerm);
        
        if (!result.Success)
            return BadRequest(ApiResponse<PagedResult<ProductDto>>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResponse(result.Data!));
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProduct(int id)
    {
        var result = await _productService.GetProductByIdAsync(id);
        
        if (!result.Success)
            return NotFound(ApiResponse<ProductDto>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<ProductDto>.SuccessResponse(result.Data!));
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct(CreateProductDto dto)
    {
        var result = await _productService.CreateProductAsync(dto);
        
        if (!result.Success)
            return BadRequest(ApiResponse<ProductDto>.ErrorResponse(result.Message!));
            
        return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.Id }, 
            ApiResponse<ProductDto>.SuccessResponse(result.Data));
    }
    
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProduct(int id, UpdateProductDto dto)
    {
        var result = await _productService.UpdateProductAsync(id, dto);
        
        if (!result.Success)
            return BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<object>.SuccessResponse(null, result.Message));
    }
    
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProduct(int id)
    {
        var result = await _productService.DeleteProductAsync(id);
        
        if (!result.Success)
            return BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<object>.SuccessResponse(null, result.Message));
    }
    
    [HttpGet("low-stock")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<List<ProductDto>>>> GetLowStockProducts()
    {
        var result = await _productService.GetLowStockProductsAsync();
        
        if (!result.Success)
            return BadRequest(ApiResponse<List<ProductDto>>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(result.Data!));
    }
}
