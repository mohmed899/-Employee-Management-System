using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.BlazorUI.Models;

public class EmployeeDto
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Employee name is required")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    
    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    
    [Required(ErrorMessage = "Salary amount is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
    public decimal? SalaryAmount { get; set; }
}

