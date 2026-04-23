using EMS.API.Data;
using EMS.API.Dtos;
using EMS.API.Models;
using EMS.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace EMS.Tests.Services;

[TestFixture]
public class AuthServiceTests
{
    private AppDbContext _dbContext = null!;
    private Mock<IConfiguration> _configurationMock = null!;
    private AuthService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _configurationMock = new Mock<IConfiguration>();
        _configurationMock.Setup(config => config["Jwt:Key"]).Returns("TestSecretKey_32Chars_ForNUnit!!");
        _configurationMock.Setup(config => config["Jwt:Issuer"]).Returns("EMS.API");
        _configurationMock.Setup(config => config["Jwt:Audience"]).Returns("EMS.Client");
        _configurationMock.Setup(config => config["Jwt:ExpiryMinutes"]).Returns("120");

        _dbContext.Users.Add(new AppUser
        {
            Id = 1,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123", 12),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        });
        _dbContext.SaveChanges();

        _service = new AuthService(_dbContext, _configurationMock.Object);
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    [Test]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var result = await _service.LoginAsync(new LoginRequestDto { Username = "admin", Password = "admin123" });

        Assert.That(result.Success, Is.True);
        Assert.That(result.Token, Is.Not.Empty);
    }

    [Test]
    public async Task LoginAsync_WrongPassword_ReturnsFailure()
    {
        var result = await _service.LoginAsync(new LoginRequestDto { Username = "admin", Password = "wrong" });

        Assert.That(result.Success, Is.False);
    }

    [Test]
    public async Task RegisterAsync_DuplicateUsername_ReturnsFailure()
    {
        var result = await _service.RegisterAsync(new RegisterRequestDto
        {
            Username = "admin",
            Password = "admin123",
            Role = "Admin"
        });

        Assert.That(result.Success, Is.False);
    }

    [Test]
    public void GenerateToken_ReturnsNonEmptyString()
    {
        var token = _service.GenerateToken(new AppUser { Id = 2, Username = "viewer", Role = "Viewer" });
        Assert.That(token, Is.Not.Empty);
    }
}
