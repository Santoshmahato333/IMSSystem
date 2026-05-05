using AutoMapper;
using InventoryManagement.Application.DTOs.AuthDTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Shared.Helpers;
using InventoryManagement.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly InventoryDbContext _context;
    private readonly JwtTokenGenerator _jwtGenerator;
    
    public AuthService(InventoryDbContext context, JwtTokenGenerator jwtGenerator)
    {
        _context = context;
        _jwtGenerator = jwtGenerator;
    }
    
    public async Task<OperationResult<LoginResponseDto>> LoginAsync(LoginDto dto)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.IsActive);
                
            if (user == null)
                return OperationResult<LoginResponseDto>.FailureResult("Invalid email or password");
                
            if (!PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                return OperationResult<LoginResponseDto>.FailureResult("Invalid email or password");
                
            // Update last login
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            
            // Generate token
            var token = _jwtGenerator.GenerateToken(user.Id, user.Email, user.Role.ToString());
            
            var response = new LoginResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                Token = token
            };
            
            return OperationResult<LoginResponseDto>.SuccessResult(response);
        }
        catch (Exception ex)
        {
            return OperationResult<LoginResponseDto>.FailureResult($"Login error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> RegisterUserAsync(RegisterUserDto dto)
    {
        try
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return OperationResult.FailureResult("User with this email already exists");
                
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = Enum.TryParse<UserRole>(dto.Role, out var role) ? role : UserRole.Staff,
                IsActive = true
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("User registered successfully");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Registration error: {ex.Message}");
        }
    }
    
    public async Task<OperationResult> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return OperationResult.FailureResult("User not found");
                
            if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
                return OperationResult.FailureResult("Current password is incorrect");
                
            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            await _context.SaveChangesAsync();
            
            return OperationResult.SuccessResult("Password changed successfully");
        }
        catch (Exception ex)
        {
            return OperationResult.FailureResult($"Password change error: {ex.Message}");
        }
    }
}
