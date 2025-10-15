using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    string GenerateToken(string username, int userId);
}

