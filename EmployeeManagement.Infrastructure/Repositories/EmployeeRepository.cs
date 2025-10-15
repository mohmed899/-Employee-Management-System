using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Employee>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Include(e => e.Salary)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Include(e => e.Salary)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}

