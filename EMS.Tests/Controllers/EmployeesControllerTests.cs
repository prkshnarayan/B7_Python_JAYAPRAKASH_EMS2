using EMS.API.Controllers;
using EMS.API.Dtos;
using EMS.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EMS.Tests.Controllers;

[TestFixture]
public class EmployeesControllerTests
{
    [Test]
    public async Task GetById_WhenEmployeeExists_ReturnsOk()
    {
        var serviceMock = new Mock<IEmployeeService>();
        serviceMock.Setup(service => service.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmployeeResponseDto
            {
                Id = 1,
                FirstName = "Aarav",
                LastName = "Sharma",
                FullName = "Aarav Sharma",
                Email = "aarav@xyz.com"
            });

        var controller = new EmployeesController(serviceMock.Object);
        var result = await controller.GetById(1, CancellationToken.None);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
    }
}
