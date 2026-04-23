using EMS.API.Dtos;
using EMS.API.Models;
using EMS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Services;

public class EmployeeService(IEmployeeRepository repository) : IEmployeeService
{
    public async Task<PagedResult<EmployeeResponseDto>> GetAllAsync(EmployeeQueryParams queryParams, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(queryParams.Page, 1);
        var pageSize = Math.Clamp(queryParams.PageSize, 1, 100);
        var search = queryParams.Search?.Trim().ToLower();

        var query = repository.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(employee =>
                employee.FirstName.ToLower().Contains(search) ||
                employee.LastName.ToLower().Contains(search) ||
                employee.Email.ToLower().Contains(search) ||
                employee.JobTitle.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Department))
        {
            var department = queryParams.Department.Trim().ToLower();
            query = query.Where(employee => employee.Department.ToLower() == department);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            var status = queryParams.Status.Trim().ToLower();
            query = query.Where(employee => employee.Status.ToLower() == status);
        }

        query = ApplySort(query, queryParams.SortBy, queryParams.SortDir);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(employee => MapToResponse(employee))
            .ToListAsync(cancellationToken);

        return new PagedResult<EmployeeResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        return employee is null ? null : MapToResponse(employee);
    }

    public async Task<DashboardSummaryDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var query = repository.Query();
        var totalEmployees = await query.CountAsync(cancellationToken);
        var activeEmployees = await query.CountAsync(employee => employee.Status == "Active", cancellationToken);
        var inactiveEmployees = await query.CountAsync(employee => employee.Status == "Inactive", cancellationToken);
        var departmentBreakdown = await query
            .GroupBy(employee => employee.Department)
            .OrderBy(group => group.Key)
            .Select(group => new DepartmentBreakdownDto
            {
                Department = group.Key,
                Count = group.Count(),
                Percentage = totalEmployees == 0 ? 0 : Math.Round((group.Count() * 100m) / totalEmployees, 2)
            })
            .ToListAsync(cancellationToken);

        var recentEmployees = await query
            .OrderByDescending(employee => employee.CreatedAt)
            .ThenByDescending(employee => employee.Id)
            .Take(5)
            .Select(employee => MapToResponse(employee))
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            InactiveEmployees = inactiveEmployees,
            TotalDepartments = departmentBreakdown.Count,
            DepartmentBreakdown = departmentBreakdown,
            RecentEmployees = recentEmployees
        };
    }

    public async Task<(bool Success, string Message, EmployeeResponseDto? Employee)> CreateAsync(EmployeeRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await repository.EmailExistsAsync(request.Email, null, cancellationToken))
        {
            return (false, "Email already exists.", null);
        }

        var employee = new Employee
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim(),
            JobTitle = request.JobTitle.Trim(),
            Status = request.Status.Trim(),
            Salary = request.Salary,
            JoinDate = request.JoinDate,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(employee, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return (true, "Employee created successfully.", MapToResponse(employee));
    }

    public async Task<(bool Success, string Message, EmployeeResponseDto? Employee)> UpdateAsync(int id, EmployeeRequestDto request, CancellationToken cancellationToken = default)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return (false, "Employee not found.", null);
        }

        if (await repository.EmailExistsAsync(request.Email, id, cancellationToken))
        {
            return (false, "Email already exists.", null);
        }

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim();
        employee.Department = request.Department.Trim();
        employee.JobTitle = request.JobTitle.Trim();
        employee.Status = request.Status.Trim();
        employee.Salary = request.Salary;
        employee.JoinDate = request.JoinDate;

        await repository.UpdateAsync(employee, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return (true, "Employee updated successfully.", MapToResponse(employee));
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return (false, "Employee not found.");
        }

        await repository.DeleteAsync(employee, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return (true, "Employee deleted successfully.");
    }

    private static IQueryable<Employee> ApplySort(IQueryable<Employee> query, string? sortBy, string? sortDir)
    {
        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var normalizedSortBy = sortBy?.Trim().ToLowerInvariant();

        return normalizedSortBy switch
        {
            "firstname" => descending ? query.OrderByDescending(employee => employee.FirstName) : query.OrderBy(employee => employee.FirstName),
            "lastname" => descending ? query.OrderByDescending(employee => employee.LastName) : query.OrderBy(employee => employee.LastName),
            "email" => descending ? query.OrderByDescending(employee => employee.Email) : query.OrderBy(employee => employee.Email),
            "department" => descending ? query.OrderByDescending(employee => employee.Department) : query.OrderBy(employee => employee.Department),
            "status" => descending ? query.OrderByDescending(employee => employee.Status) : query.OrderBy(employee => employee.Status),
            "salary" => descending ? query.OrderByDescending(employee => employee.Salary) : query.OrderBy(employee => employee.Salary),
            "joindate" => descending ? query.OrderByDescending(employee => employee.JoinDate) : query.OrderBy(employee => employee.JoinDate),
            _ => descending ? query.OrderByDescending(employee => employee.CreatedAt) : query.OrderBy(employee => employee.CreatedAt)
        };
    }

    private static EmployeeResponseDto MapToResponse(Employee employee) => new()
    {
        Id = employee.Id,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        FullName = $"{employee.FirstName} {employee.LastName}",
        Email = employee.Email,
        Department = employee.Department,
        JobTitle = employee.JobTitle,
        Status = employee.Status,
        Salary = employee.Salary,
        JoinDate = employee.JoinDate,
        CreatedAt = employee.CreatedAt
    };
}
