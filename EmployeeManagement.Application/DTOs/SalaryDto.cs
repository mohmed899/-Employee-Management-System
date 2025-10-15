namespace EmployeeManagement.Application.DTOs;

public class SalaryDto
{
    public int Id { get; set; }
    public int EmpId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

