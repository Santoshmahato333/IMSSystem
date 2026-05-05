using InventoryManagement.Application.DTOs.AuthDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        
        if (!result.Success)
            return Unauthorized(ApiResponse<LoginResponseDto>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result.Data!));
    }
    
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Register(RegisterUserDto dto)
    {
        var result = await _authService.RegisterUserAsync(dto);
        
        if (!result.Success)
            return BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<object>.SuccessResponse(null, result.Message));
    }
    
    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid user"));
            
        var result = await _authService.ChangePasswordAsync(userId, dto.OldPassword, dto.NewPassword);
        
        if (!result.Success)
            return BadRequest(ApiResponse<object>.ErrorResponse(result.Message!));
            
        return Ok(ApiResponse<object>.SuccessResponse(null, result.Message));
    }
}

public class ChangePasswordDto
{
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
