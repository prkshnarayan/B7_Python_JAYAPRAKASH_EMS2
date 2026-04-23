using EMS.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(100);
            entity.Property(u => u.Role).HasMaxLength(20);
        });

        var createdAt = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        var joinDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FirstName = "Aarav", LastName = "Sharma", Email = "aarav.sharma@xyz.com", Department = "Engineering", JobTitle = "Software Engineer", Status = "Active", Salary = 820000m, JoinDate = joinDate, CreatedAt = createdAt.AddDays(1) },
            new Employee { Id = 2, FirstName = "Priya", LastName = "Nair", Email = "priya.nair@xyz.com", Department = "Engineering", JobTitle = "QA Engineer", Status = "Active", Salary = 640000m, JoinDate = joinDate.AddDays(3), CreatedAt = createdAt.AddDays(2) },
            new Employee { Id = 3, FirstName = "Rahul", LastName = "Verma", Email = "rahul.verma@xyz.com", Department = "HR", JobTitle = "HR Manager", Status = "Active", Salary = 710000m, JoinDate = joinDate.AddDays(6), CreatedAt = createdAt.AddDays(3) },
            new Employee { Id = 4, FirstName = "Sneha", LastName = "Iyer", Email = "sneha.iyer@xyz.com", Department = "Finance", JobTitle = "Financial Analyst", Status = "Inactive", Salary = 690000m, JoinDate = joinDate.AddDays(8), CreatedAt = createdAt.AddDays(4) },
            new Employee { Id = 5, FirstName = "Vikram", LastName = "Singh", Email = "vikram.singh@xyz.com", Department = "Engineering", JobTitle = "Tech Lead", Status = "Active", Salary = 1180000m, JoinDate = joinDate.AddDays(9), CreatedAt = createdAt.AddDays(5) },
            new Employee { Id = 6, FirstName = "Neha", LastName = "Kapoor", Email = "neha.kapoor@xyz.com", Department = "Marketing", JobTitle = "Marketing Executive", Status = "Active", Salary = 560000m, JoinDate = joinDate.AddDays(12), CreatedAt = createdAt.AddDays(6) },
            new Employee { Id = 7, FirstName = "Arjun", LastName = "Das", Email = "arjun.das@xyz.com", Department = "Sales", JobTitle = "Sales Associate", Status = "Active", Salary = 590000m, JoinDate = joinDate.AddDays(14), CreatedAt = createdAt.AddDays(7) },
            new Employee { Id = 8, FirstName = "Meera", LastName = "Joshi", Email = "meera.joshi@xyz.com", Department = "Support", JobTitle = "Support Engineer", Status = "Inactive", Salary = 520000m, JoinDate = joinDate.AddDays(17), CreatedAt = createdAt.AddDays(8) },
            new Employee { Id = 9, FirstName = "Karan", LastName = "Malhotra", Email = "karan.malhotra@xyz.com", Department = "Finance", JobTitle = "Accountant", Status = "Active", Salary = 610000m, JoinDate = joinDate.AddDays(18), CreatedAt = createdAt.AddDays(9) },
            new Employee { Id = 10, FirstName = "Ananya", LastName = "Rao", Email = "ananya.rao@xyz.com", Department = "Engineering", JobTitle = "Product Designer", Status = "Active", Salary = 780000m, JoinDate = joinDate.AddDays(22), CreatedAt = createdAt.AddDays(10) },
            new Employee { Id = 11, FirstName = "Dev", LastName = "Patel", Email = "dev.patel@xyz.com", Department = "Operations", JobTitle = "Operations Analyst", Status = "Active", Salary = 650000m, JoinDate = joinDate.AddDays(26), CreatedAt = createdAt.AddDays(11) },
            new Employee { Id = 12, FirstName = "Ishita", LastName = "Sen", Email = "ishita.sen@xyz.com", Department = "Marketing", JobTitle = "Content Strategist", Status = "Active", Salary = 600000m, JoinDate = joinDate.AddDays(29), CreatedAt = createdAt.AddDays(12) },
            new Employee { Id = 13, FirstName = "Rohan", LastName = "Bose", Email = "rohan.bose@xyz.com", Department = "Support", JobTitle = "Customer Success Manager", Status = "Inactive", Salary = 730000m, JoinDate = joinDate.AddDays(31), CreatedAt = createdAt.AddDays(13) },
            new Employee { Id = 14, FirstName = "Pooja", LastName = "Kulkarni", Email = "pooja.kulkarni@xyz.com", Department = "HR", JobTitle = "Talent Acquisition Specialist", Status = "Active", Salary = 620000m, JoinDate = joinDate.AddDays(34), CreatedAt = createdAt.AddDays(14) },
            new Employee { Id = 15, FirstName = "Manish", LastName = "Gupta", Email = "manish.gupta@xyz.com", Department = "Sales", JobTitle = "Regional Sales Manager", Status = "Active", Salary = 940000m, JoinDate = joinDate.AddDays(38), CreatedAt = createdAt.AddDays(15) }
        );

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123", 12),
                Role = "Admin",
                CreatedAt = createdAt
            },
            new AppUser
            {
                Id = 2,
                Username = "viewer",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("viewer123", 12),
                Role = "Viewer",
                CreatedAt = createdAt
            }
        );
    }
}
