using System.ComponentModel.DataAnnotations;

namespace EMS.API.Models;

public class Employee
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Active";

    [Range(0, 10000000)]
    public decimal Salary { get; set; }

    public DateTime JoinDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
