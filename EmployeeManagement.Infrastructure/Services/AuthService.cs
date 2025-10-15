using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService, ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto request)
    {
        try
        {
            _logger.LogInformation("Authenticating user: {Username}", request.Username);
            
            var users = await _unitOfWork.Users.FindAsync(u => u.Username == request.Username);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                _logger.LogWarning("User not found: {Username}", request.Username);
                return null;
            }

            if (!VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid password for user: {Username}", request.Username);
                return null;
            }

            var token = _jwtService.GenerateToken(user);
            
            _logger.LogInformation("User authenticated successfully: {Username}", request.Username);

            return new LoginResponseDto
            {
                Token = token,
                Username = user.Username
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authenticating user: {Username}", request.Username);
            throw;
        }
    }

    public async Task<bool> RegisterUserAsync(string username, string password)
    {
        try
        {
            _logger.LogInformation("Registering new user: {Username}", username);
            
            var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Username == username);
            if (existingUsers.Any())
            {
                _logger.LogWarning("Username already exists: {Username}", username);
                return false;
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password)
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("User registered successfully: {Username}", username);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user: {Username}", username);
            throw;
        }
    }

    private string HashPassword(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        var hash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        return hash == passwordHash;
    }
}

