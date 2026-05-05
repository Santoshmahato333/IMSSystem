using InventoryManagement.Application.DTOs.AuthDTOs;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.Application.Interfaces;

public interface IAuthService
{
    Task<OperationResult<LoginResponseDto>> LoginAsync(LoginDto dto);
    Task<OperationResult> RegisterUserAsync(RegisterUserDto dto);
    Task<OperationResult> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
}
