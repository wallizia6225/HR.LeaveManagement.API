using HR.LeaveManagement.API.Dtos;
using HR.LeaveManagement.API.Models;

namespace HR.LeaveManagement.API.Services;

public interface ILeaveService
{
    Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto);
    Task<List<LeaveRequestResponseDto>> GetLeaveRequestsAsync(LeaveRequestFilterDto? filter = null);
    Task<LeaveRequestResponseDto?> GetLeaveRequestByIdAsync(int id);
    Task<LeaveRequestResponseDto> ProcessLeaveRequestAsync(int id, ProcessLeaveRequestDto dto, int processorId);
    Task CancelLeaveRequestAsync(int id);

    Task<List<LeaveBalanceDto>> GetEmployeeBalancesAsync(int employeeId);
    Task CalculateAccruedLeavesAsync(int employeeId);

    Task<LeaveSettlement> CreateSettlementAsync(CreateSettlementDto dto);
    Task<List<SettlementResponseDto>> GetSettlementsAsync(int? employeeId = null);

    // Validation helpers
    Task<bool> HasOverlappingRequestsAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId = null);
    int CalculateBusinessDays(DateTime startDate, DateTime endDate);
}