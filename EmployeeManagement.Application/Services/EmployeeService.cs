using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Exceptions;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IUnitOfWork unitOfWork, ILogger<EmployeeService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all employees");
            
            var employees = await _unitOfWork.Employees.GetAllWithDetailsAsync();
            
            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                ManagerId = e.ManagerId,
                ManagerName = e.Manager?.Name,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name,
                SalaryAmount = e.Salary?.Amount
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all employees");
            throw;
        }
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Retrieving employee with ID: {EmployeeId}", id);
            
            var employee = await _unitOfWork.Employees.GetByIdWithDetailsAsync(id);
            
            if (employee == null)
            {
                _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
                return null;
            }

            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                ManagerId = employee.ManagerId,
                ManagerName = employee.Manager?.Name,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name,
                SalaryAmount = employee.Salary?.Amount
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving employee with ID: {EmployeeId}", id);
            throw;
        }
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto)
    {
        try
        {
            _logger.LogInformation("Creating new employee: {EmployeeName}", dto.Name);
            
            // Validate department exists
            if (!await _unitOfWork.Departments.ExistsAsync(dto.DepartmentId))
            {
                throw new ValidationException($"Department with ID {dto.DepartmentId} does not exist");
            }

            // Validate manager exists if provided
            if (dto.ManagerId.HasValue && !await _unitOfWork.Employees.ExistsAsync(dto.ManagerId.Value))
            {
                throw new ValidationException($"Manager with ID {dto.ManagerId} does not exist");
            }

            await _unitOfWork.BeginTransactionAsync();

            var employee = new Employee
            {
                Name = dto.Name,
                ManagerId = dto.ManagerId,
                DepartmentId = dto.DepartmentId
            };

            var createdEmployee = await _unitOfWork.Employees.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            var salary = new Salary
            {
                EmpId = createdEmployee.Id,
                Amount = dto.SalaryAmount
            };

            await _unitOfWork.Salaries.AddAsync(salary);
            await _unitOfWork.SaveChangesAsync();
            
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Successfully created employee with ID: {EmployeeId}", createdEmployee.Id);

            return await GetEmployeeByIdAsync(createdEmployee.Id) 
                   ?? throw new Exception("Failed to retrieve created employee");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error creating employee: {EmployeeName}", dto.Name);
            throw;
        }
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto)
    {
        try
        {
            _logger.LogInformation("Updating employee with ID: {EmployeeId}", id);
            
            var employee = await _unitOfWork.Employees.GetByIdWithDetailsAsync(id);
            
            if (employee == null)
            {
                _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
                throw new NotFoundException("Employee", id);
            }

            // Validate department exists
            if (!await _unitOfWork.Departments.ExistsAsync(dto.DepartmentId))
            {
                throw new ValidationException($"Department with ID {dto.DepartmentId} does not exist");
            }

            // Validate manager exists if provided
            if (dto.ManagerId.HasValue && !await _unitOfWork.Employees.ExistsAsync(dto.ManagerId.Value))
            {
                throw new ValidationException($"Manager with ID {dto.ManagerId} does not exist");
            }

            // Prevent self-reference
            if (dto.ManagerId.HasValue && dto.ManagerId.Value == id)
            {
                throw new ValidationException("An employee cannot be their own manager");
            }

            await _unitOfWork.BeginTransactionAsync();

            employee.Name = dto.Name;
            employee.ManagerId = dto.ManagerId;
            employee.DepartmentId = dto.DepartmentId;

            await _unitOfWork.Employees.UpdateAsync(employee);

            // Update salary
            if (employee.Salary != null)
            {
                employee.Salary.Amount = dto.SalaryAmount;
                await _unitOfWork.Salaries.UpdateAsync(employee.Salary);
            }
            else
            {
                var salary = new Salary
                {
                    EmpId = id,
                    Amount = dto.SalaryAmount
                };
                await _unitOfWork.Salaries.AddAsync(salary);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Successfully updated employee with ID: {EmployeeId}", id);

            return await GetEmployeeByIdAsync(id);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error updating employee with ID: {EmployeeId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        try
        {
            _logger.LogInformation("Deleting employee with ID: {EmployeeId}", id);
            
            var employee = await _unitOfWork.Employees.GetByIdWithDetailsAsync(id);
            
            if (employee == null)
            {
                _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
                return false;
            }

            await _unitOfWork.BeginTransactionAsync();

            // Delete salary first
            if (employee.Salary != null)
            {
                await _unitOfWork.Salaries.DeleteAsync(employee.Salary);
            }

            await _unitOfWork.Employees.DeleteAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Successfully deleted employee with ID: {EmployeeId}", id);
            
            return true;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error deleting employee with ID: {EmployeeId}", id);
            throw;
        }
    }
}

