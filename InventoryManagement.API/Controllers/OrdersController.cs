using InventoryManagement.Application.DTOs.OrderDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _service;
    
    public PurchaseOrdersController(IPurchaseOrderService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<PurchaseOrderDto>>>> GetAll(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _service.GetAllPurchaseOrdersAsync(pageNumber, pageSize);
        return result.Success 
            ? Ok(ApiResponse<PagedResult<PurchaseOrderDto>>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<PagedResult<PurchaseOrderDto>>.ErrorResponse(result.Message!));
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Get(int id)
    {
        var result = await _service.GetPurchaseOrderByIdAsync(id);
        return result.Success 
            ? Ok(ApiResponse<PurchaseOrderDto>.SuccessResponse(result.Data!))
            : NotFound(ApiResponse<PurchaseOrderDto>.ErrorResponse(result.Message!));
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Create(CreatePurchaseOrderDto dto)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.CreatePurchaseOrderAsync(dto, userName);
        return result.Success 
            ? CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, 
                ApiResponse<PurchaseOrderDto>.SuccessResponse(result.Data))
            : BadRequest(ApiResponse<PurchaseOrderDto>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Approve(int id)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.ApprovePurchaseOrderAsync(id, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/complete")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Complete(int id, [FromQuery] int warehouseId)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.CompletePurchaseOrderAsync(id, warehouseId, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
    {
        var result = await _service.CancelPurchaseOrderAsync(id);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
}

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class SalesOrdersController : ControllerBase
{
    private readonly ISalesOrderService _service;
    
    public SalesOrdersController(ISalesOrderService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SalesOrderDto>>>> GetAll(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _service.GetAllSalesOrdersAsync(pageNumber, pageSize);
        return result.Success 
            ? Ok(ApiResponse<PagedResult<SalesOrderDto>>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<PagedResult<SalesOrderDto>>.ErrorResponse(result.Message!));
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Get(int id)
    {
        var result = await _service.GetSalesOrderByIdAsync(id);
        return result.Success 
            ? Ok(ApiResponse<SalesOrderDto>.SuccessResponse(result.Data!))
            : NotFound(ApiResponse<SalesOrderDto>.ErrorResponse(result.Message!));
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Create(CreateSalesOrderDto dto)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.CreateSalesOrderAsync(dto, userName);
        return result.Success 
            ? CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, 
                ApiResponse<SalesOrderDto>.SuccessResponse(result.Data))
            : BadRequest(ApiResponse<SalesOrderDto>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Approve(int id)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.ApproveSalesOrderAsync(id, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/complete")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Complete(int id, [FromQuery] int warehouseId)
    {
        var userName = User.Identity?.Name ?? "System";
        var result = await _service.CompleteSalesOrderAsync(id, warehouseId, userName);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
    {
        var result = await _service.CancelSalesOrderAsync(id);
        return result.Success 
            ? Ok(ApiResponse<object>.SuccessResponse(null, result.Message))
            : BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
    }
    
    [HttpGet("{id}/invoice")]
    public async Task<ActionResult<ApiResponse<string>>> GetInvoice(int id)
    {
        var result = await _service.GenerateInvoiceAsync(id);
        return result.Success 
            ? Ok(ApiResponse<string>.SuccessResponse(result.Data!))
            : BadRequest(ApiResponse<string>.ErrorResponse(result.Message!));
    }
}
