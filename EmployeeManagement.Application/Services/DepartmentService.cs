using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(IUnitOfWork unitOfWork, ILogger<DepartmentService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all departments");
            
            var departments = await _unitOfWork.Departments.GetAllAsync();
            
            return departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all departments");
            throw;
        }
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Retrieving department with ID: {DepartmentId}", id);
            
            var department = await _unitOfWork.Departments.GetByIdAsync(id);
            
            if (department == null)
            {
                _logger.LogWarning("Department with ID: {DepartmentId} not found", id);
                return null;
            }

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving department with ID: {DepartmentId}", id);
            throw;
        }
    }
}

