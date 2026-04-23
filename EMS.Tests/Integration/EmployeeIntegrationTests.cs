using EMS.API.Data;
using EMS.API.Dtos;
using EMS.API.Models;
using EMS.API.Repositories;
using EMS.API.Services;
using Microsoft.EntityFrameworkCore;

namespace EMS.Tests.Integration;

[TestFixture]
public class EmployeeIntegrationTests
{
    private AppDbContext _dbContext = null!;
    private EmployeeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        var repository = new EmployeeRepository(_dbContext);
        _service = new EmployeeService(repository);
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    [Test]
    public async Task CreateAsync_PersistsEmployee()
    {
        var request = new EmployeeRequestDto
        {
            FirstName = "Kriti",
            LastName = "Jain",
            Email = "kriti.jain@xyz.com",
            Department = "Engineering",
            JobTitle = "Backend Engineer",
            Status = "Active",
            Salary = 900000m,
            JoinDate = DateTime.UtcNow.Date
        };

        var result = await _service.CreateAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(await _dbContext.Employees.AnyAsync(item => item.Email == request.Email), Is.True);
    }

    [Test]
    public async Task DeleteAsync_RemovesEmployee()
    {
        _dbContext.Employees.Add(new Employee
        {
            FirstName = "ToDelete",
            LastName = "User",
            Email = "delete@xyz.com",
            Department = "HR",
            JobTitle = "Coordinator",
            Status = "Active",
            Salary = 300000m,
            JoinDate = DateTime.UtcNow.Date,
            CreatedAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();

        var employee = await _dbContext.Employees.SingleAsync();
        var result = await _service.DeleteAsync(employee.Id);

        Assert.That(result.Success, Is.True);
        Assert.That(await _dbContext.Employees.AnyAsync(item => item.Id == employee.Id), Is.False);
    }

    [Test]
    public async Task CreateAsync_DuplicateEmail_ReturnsFailure()
    {
        _dbContext.Employees.Add(new Employee
        {
            FirstName = "Existing",
            LastName = "User",
            Email = "duplicate@xyz.com",
            Department = "HR",
            JobTitle = "Lead",
            Status = "Active",
            Salary = 300000m,
            JoinDate = DateTime.UtcNow.Date,
            CreatedAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();

        var result = await _service.CreateAsync(new EmployeeRequestDto
        {
            FirstName = "New",
            LastName = "User",
            Email = "duplicate@xyz.com",
            Department = "Engineering",
            JobTitle = "Engineer",
            Status = "Active",
            Salary = 500000m,
            JoinDate = DateTime.UtcNow.Date
        });

        Assert.That(result.Success, Is.False);
    }

    [Test]
    public async Task GetDashboardAsync_ReturnsCounts()
    {
        _dbContext.Employees.AddRange(
            new Employee
            {
                FirstName = "One",
                LastName = "A",
                Email = "one@xyz.com",
                Department = "Engineering",
                JobTitle = "Engineer",
                Status = "Active",
                Salary = 100m,
                JoinDate = DateTime.UtcNow.Date,
                CreatedAt = DateTime.UtcNow
            },
            new Employee
            {
                FirstName = "Two",
                LastName = "B",
                Email = "two@xyz.com",
                Department = "HR",
                JobTitle = "HR",
                Status = "Inactive",
                Salary = 100m,
                JoinDate = DateTime.UtcNow.Date,
                CreatedAt = DateTime.UtcNow.AddMinutes(1)
            });
        await _dbContext.SaveChangesAsync();

        var dashboard = await _service.GetDashboardAsync();

        Assert.That(dashboard.TotalEmployees, Is.EqualTo(2));
        Assert.That(dashboard.ActiveEmployees, Is.EqualTo(1));
        Assert.That(dashboard.InactiveEmployees, Is.EqualTo(1));
    }
}
