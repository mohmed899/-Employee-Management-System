using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Interfaces;

public interface ISalaryService
{
    Task<IEnumerable<SalaryDto>> GetAllSalariesAsync();
}

