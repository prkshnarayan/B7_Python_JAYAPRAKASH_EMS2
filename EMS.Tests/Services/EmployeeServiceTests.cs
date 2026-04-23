using EMS.API.Dtos;
using EMS.API.Models;
using EMS.API.Repositories;
using EMS.API.Services;
using Moq;

namespace EMS.Tests.Services;

[TestFixture]
public class EmployeeServiceTests
{
    private Mock<IEmployeeRepository> _repositoryMock = null!;
    private EmployeeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _service = new EmployeeService(_repositoryMock.Object);
    }

    [Test]
    public async Task GetByIdAsync_ValidId_ReturnsMappedDto()
    {
        var employee = new Employee
        {
            Id = 1,
            FirstName = "Priya",
            LastName = "Prabhu",
            Email = "priya@xyz.com",
            Department = "Engineering",
            JobTitle = "QA Engineer",
            Status = "Active",
            Salary = 500000m,
            JoinDate = DateTime.UtcNow
        };

        _repositoryMock.Setup(repo => repo.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.FirstName, Is.EqualTo("Priya"));
        _repositoryMock.Verify(repo => repo.GetByIdAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_InvalidId_ReturnsNull()
    {
        _repositoryMock.Setup(repo => repo.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_NewEmployee_CallsAddAndSave()
    {
        var request = new EmployeeRequestDto
        {
            FirstName = "Asha",
            LastName = "Roy",
            Email = "asha@xyz.com",
            Department = "HR",
            JobTitle = "Recruiter",
            Status = "Active",
            Salary = 420000m,
            JoinDate = DateTime.UtcNow.Date
        };

        _repositoryMock.Setup(repo => repo.EmailExistsAsync(request.Email, null, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _service.CreateAsync(request);

        Assert.That(result.Success, Is.True);
        _repositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(repo => repo.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
