using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Application.DTOs;

public class UpdateEmployeeDto
{
    [Required(ErrorMessage = "Employee name is required")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    public int? ManagerId { get; set; }
    
    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; set; }
    
    [Required(ErrorMessage = "Salary amount is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
    public decimal SalaryAmount { get; set; }
}

