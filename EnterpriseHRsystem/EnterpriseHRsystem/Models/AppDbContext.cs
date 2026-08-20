using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRsystem.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Identity tables ke liye zaroori

            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "Human Resources", DepartmentCode = "HR", Description = "Handles recruitment and employee relations", IsActive = true, CreatedDate = new DateTime(2026, 1, 1) },
                new Department { DepartmentId = 2, DepartmentName = "Information Technology", DepartmentCode = "IT", Description = "Manages software and network infrastructure", IsActive = true, CreatedDate = new DateTime(2026, 1, 1) },
                new Department { DepartmentId = 3, DepartmentName = "Finance", DepartmentCode = "FIN", Description = "Handles accounting and financial reporting", IsActive = true, CreatedDate = new DateTime(2026, 1, 1) },
                new Department { DepartmentId = 4, DepartmentName = "Marketing", DepartmentCode = "MKT", Description = "Handles branding and advertising", IsActive = true, CreatedDate = new DateTime(2026, 1, 1) },
                new Department { DepartmentId = 5, DepartmentName = "Sales", DepartmentCode = "SALES", Description = "Handles client acquisition and revenue", IsActive = true, CreatedDate = new DateTime(2026, 1, 1) }
            );
        }
    }
}