using InventoryManagement.Application.DTOs.StockDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;
    
    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }
    
    [HttpGet("product/{productId}")]
    public async Task<ActionResult<ApiResponse<List<StockDto>>>> GetByProduct(int productId)
    {
        var result = await _stockService.GetStockByProductIdAsync(productId);
        return result.Success 
            ? Ok(ApiResponse<List<StockDto>>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<List<StockDto>>.ErrorResponse(result.Message!));
    }
    
    [HttpGet("warehouse/{warehouseId}")]
    public async Task<ActionResult<ApiResponse<List<StockDto>>>> GetByWarehouse(int warehouseId)
    {
        var result = await _stockService.GetStockByWarehouseIdAsync(warehouseId);
        return result.Success 
            ? Ok(ApiResponse<List<StockDto>>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<List<StockDto>>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("adjust")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> AdjustStock(StockAdjustmentDto dto)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _stockService.AdjustStockAsync(dto, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("transfer")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> TransferStock(StockTransferDto dto)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _stockService.TransferStockAsync(dto, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpGet("low-stock-report")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<List<LowStockReportDto>>>> GetLowStockReport()
    {
        var result = await _stockService.GetLowStockReportAsync();
        return result.Success 
            ? Ok(ApiResponse<List<LowStockReportDto>>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<List<LowStockReportDto>>.ErrorResponse(result.Message!));
    }
}
