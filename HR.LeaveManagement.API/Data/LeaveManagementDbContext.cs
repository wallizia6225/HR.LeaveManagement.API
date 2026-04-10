using HR.LeaveManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.API.Data
{
    public class LeaveManagementDbContext : DbContext
{
    public LeaveManagementDbContext(DbContextOptions<LeaveManagementDbContext> options) 
        : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveType> LeaveTypes { get; set; }
    public DbSet<LeaveBalance> LeaveBalances { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveSettlement> LeaveSettlements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relationships
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(lr => lr.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(lr => lr.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(lr => lr.LeaveType)
            .WithMany(lt => lt.LeaveRequests)
            .HasForeignKey(lr => lr.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveBalance>()
            .HasOne(lb => lb.Employee)
            .WithMany(e => e.LeaveBalances)
            .HasForeignKey(lb => lb.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LeaveBalance>()
            .HasOne(lb => lb.LeaveType)
            .WithMany(lt => lt.LeaveBalances)
            .HasForeignKey(lb => lb.LeaveTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LeaveSettlement>()
            .HasOne(ls => ls.Employee)
            .WithMany()
            .HasForeignKey(ls => ls.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveSettlement>()
            .HasOne(ls => ls.LeaveType)
            .WithMany()
            .HasForeignKey(ls => ls.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed default leave types
        modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType 
            { 
                Id = 1, 
                Name = "Annual Vacation", 
                Description = "Standard paid time off", 
                DefaultDays = 20, 
                IsAccrued = true 
            },
            new LeaveType 
            { 
                Id = 2, 
                Name = "Sick Leave", 
                Description = "Medical leave", 
                DefaultDays = 10, 
                IsAccrued = false 
            },
            new LeaveType 
            { 
                Id = 3, 
                Name = "Personal Leave", 
                Description = "Private matters", 
                DefaultDays = 5, 
                IsAccrued = false 
            },
            new LeaveType 
            { 
                Id = 4, 
                Name = "Maternity", 
                Description = "Parental leave", 
                DefaultDays = 90, 
                IsAccrued = true 
            }
        );

        // Seed sample employee
        modelBuilder.Entity<Employee>().HasData(
            new Employee 
            { 
                Id = 1, 
                FirstName = "John", 
                LastName = "Doe", 
                Email = "john.doe@company.com", 
                HireDate = new DateTime(2023, 1, 15) 
            }
        );

        // Seed initial balances for 2026
        modelBuilder.Entity<LeaveBalance>().HasData(
            new LeaveBalance { Id = 1, EmployeeId = 1, LeaveTypeId = 1, TotalDays = 20, UsedDays = 0, Year = 2026 },
            new LeaveBalance { Id = 2, EmployeeId = 1, LeaveTypeId = 2, TotalDays = 10, UsedDays = 0, Year = 2026 },
            new LeaveBalance { Id = 3, EmployeeId = 1, LeaveTypeId = 3, TotalDays = 5, UsedDays = 0, Year = 2026 }
        );
    }
}
}
