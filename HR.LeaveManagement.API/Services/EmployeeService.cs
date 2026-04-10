using HR.LeaveManagement.API.Data;
using HR.LeaveManagement.API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly LeaveManagementDbContext _context;

        public EmployeeService(LeaveManagementDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Where(e => e.Id == id)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    HireDate = e.HireDate,
                    CreatedAt = e.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync()
        {
            return await _context.Employees
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    HireDate = e.HireDate,
                    CreatedAt = e.CreatedAt
                })
                .ToListAsync();
        }
    }
}