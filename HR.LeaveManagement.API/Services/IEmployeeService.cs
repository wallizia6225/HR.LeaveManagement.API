using HR.LeaveManagement.API.Dtos;

namespace HR.LeaveManagement.API.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
        Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync();
    }
}
