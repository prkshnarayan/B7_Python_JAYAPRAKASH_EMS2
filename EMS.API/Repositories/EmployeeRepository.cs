using EMS.API.Data;
using EMS.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories;

public class EmployeeRepository(AppDbContext dbContext) : IEmployeeRepository
{
    public IQueryable<Employee> Query() => dbContext.Employees.AsNoTracking();

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Employees.FirstOrDefaultAsync(employee => employee.Id == id, cancellationToken);

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default) =>
        await dbContext.Employees.AddAsync(employee, cancellationToken);

    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        dbContext.Employees.Update(employee);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        dbContext.Employees.Remove(employee);
        return Task.CompletedTask;
    }

    public Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default) =>
        dbContext.Employees.AnyAsync(
            employee => employee.Email.ToLower() == email.ToLower() && (!excludeId.HasValue || employee.Id != excludeId.Value),
            cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
