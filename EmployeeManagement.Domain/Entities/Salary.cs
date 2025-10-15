namespace EmployeeManagement.Domain.Entities;

public class Salary
{
    public int Id { get; set; }
    public int EmpId { get; set; }
    public decimal Amount { get; set; }
    
    // Navigation property
    public Employee Employee { get; set; } = null!;
}

