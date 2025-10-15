using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public class SalaryService : ISalaryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SalaryService> _logger;

    public SalaryService(IUnitOfWork unitOfWork, ILogger<SalaryService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<SalaryDto>> GetAllSalariesAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all salaries");
            
            var salaries = await _unitOfWork.Salaries.GetAllAsync();
            var employees = await _unitOfWork.Employees.GetAllAsync();
            
            var employeeDict = employees.ToDictionary(e => e.Id, e => e.Name);
            
            return salaries.Select(s => new SalaryDto
            {
                Id = s.Id,
                EmpId = s.EmpId,
                EmployeeName = employeeDict.ContainsKey(s.EmpId) ? employeeDict[s.EmpId] : "Unknown",
                Amount = s.Amount
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all salaries");
            throw;
        }
    }
}

