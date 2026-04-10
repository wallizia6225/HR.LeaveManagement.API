using HR.LeaveManagement.API.Data;
using HR.LeaveManagement.API.Dtos;
using HR.LeaveManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.API.Services;

public class LeaveService : ILeaveService
{
    private readonly LeaveManagementDbContext _context;

    public LeaveService(LeaveManagementDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto)
    {
        // Validation 1: Date logic
        if (dto.EndDate < dto.StartDate)
            throw new InvalidOperationException("End date must be greater than or equal to start date.");

        // Validation 2: Calculate business days
        int businessDays = CalculateBusinessDays(dto.StartDate, dto.EndDate);
        if (businessDays <= 0)
            throw new InvalidOperationException("Leave must be at least 1 business day.");

        // Validation 3: Check overlapping
        bool hasOverlap = await HasOverlappingRequestsAsync(dto.EmployeeId, dto.StartDate, dto.EndDate);
        if (hasOverlap)
            throw new InvalidOperationException("You have an overlapping leave request for these dates.");

        // Validation 4: Check balance
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(b => b.EmployeeId == dto.EmployeeId
                && b.LeaveTypeId == dto.LeaveTypeId
                && b.Year == DateTime.UtcNow.Year);

        if (balance == null)
            throw new InvalidOperationException("Leave balance not found for this type.");

        if (balance.RemainingDays < businessDays)
            throw new InvalidOperationException($"Insufficient leave balance. Available: {balance.RemainingDays}, Requested: {businessDays}");

        // Create request
        var request = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            DaysRequested = businessDays,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending
        };

        _context.LeaveRequests.Add(request);
        await _context.SaveChangesAsync();

        return await GetLeaveRequestByIdAsync(request.Id)
            ?? throw new InvalidOperationException("Failed to create request.");
    }

    public async Task<List<LeaveRequestResponseDto>> GetLeaveRequestsAsync(LeaveRequestFilterDto? filter = null)
    {
        var query = _context.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .AsQueryable();

        if (filter?.EmployeeId.HasValue == true)
            query = query.Where(r => r.EmployeeId == filter.EmployeeId);

        if (!string.IsNullOrEmpty(filter?.Status) && Enum.TryParse<LeaveStatus>(filter.Status, true, out var status))
            query = query.Where(r => r.Status == status);

        if (filter?.LeaveTypeId.HasValue == true)
            query = query.Where(r => r.LeaveTypeId == filter.LeaveTypeId);

        if (filter?.FromDate.HasValue == true)
            query = query.Where(r => r.StartDate >= filter.FromDate);

        if (filter?.ToDate.HasValue == true)
            query = query.Where(r => r.EndDate <= filter.ToDate);

        return await query.OrderByDescending(r => r.RequestedAt)
            .Select(r => new LeaveRequestResponseDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = $"{r.Employee.FirstName} {r.Employee.LastName}",
                LeaveTypeId = r.LeaveTypeId,
                LeaveTypeName = r.LeaveType.Name,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                DaysRequested = r.DaysRequested,
                Reason = r.Reason,
                Status = r.Status.ToString(),
                RequestedAt = r.RequestedAt,
                RejectionReason = r.RejectionReason
            }).ToListAsync();
    }

    public async Task<LeaveRequestResponseDto?> GetLeaveRequestByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .Where(r => r.Id == id)
            .Select(r => new LeaveRequestResponseDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = $"{r.Employee.FirstName} {r.Employee.LastName}",
                LeaveTypeId = r.LeaveTypeId,
                LeaveTypeName = r.LeaveType.Name,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                DaysRequested = r.DaysRequested,
                Reason = r.Reason,
                Status = r.Status.ToString(),
                RequestedAt = r.RequestedAt,
                RejectionReason = r.RejectionReason
            }).FirstOrDefaultAsync();
    }

    public async Task<LeaveRequestResponseDto> ProcessLeaveRequestAsync(int id, ProcessLeaveRequestDto dto, int processorId)
    {
        var request = await _context.LeaveRequests
            .Include(r => r.LeaveType)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null)
            throw new KeyNotFoundException("Leave request not found.");

        if (request.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Request has already been processed.");

        if (dto.IsApproved)
        {
            // Deduct balance
            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeId == request.EmployeeId
                    && b.LeaveTypeId == request.LeaveTypeId
                    && b.Year == request.StartDate.Year);

            if (balance == null || balance.RemainingDays < request.DaysRequested)
                throw new InvalidOperationException("Insufficient balance to approve this request.");

            balance.UsedDays += request.DaysRequested;
            balance.LastUpdated = DateTime.UtcNow;
            request.Status = LeaveStatus.Approved;
        }
        else
        {
            request.Status = LeaveStatus.Rejected;
            request.RejectionReason = dto.RejectionReason ?? "No reason provided.";
        }

        request.ProcessedAt = DateTime.UtcNow;
        request.ProcessedById = processorId;

        await _context.SaveChangesAsync();

        return await GetLeaveRequestByIdAsync(id)
            ?? throw new InvalidOperationException("Failed to process request.");
    }

    public async Task CancelLeaveRequestAsync(int id)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null)
            throw new KeyNotFoundException("Leave request not found.");

        if (request.Status == LeaveStatus.Cancelled)
            throw new InvalidOperationException("Request is already cancelled.");

        // Rollback balance if it was approved
        if (request.Status == LeaveStatus.Approved)
        {
            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeId == request.EmployeeId
                    && b.LeaveTypeId == request.LeaveTypeId
                    && b.Year == request.StartDate.Year);

            if (balance != null)
            {
                balance.UsedDays -= request.DaysRequested;
                balance.LastUpdated = DateTime.UtcNow;
            }
        }

        request.Status = LeaveStatus.Cancelled;
        await _context.SaveChangesAsync();
    }

    public async Task<List<LeaveBalanceDto>> GetEmployeeBalancesAsync(int employeeId)
    {
        return await _context.LeaveBalances
            .Include(b => b.LeaveType)
            .Include(b => b.Employee)
            .Where(b => b.EmployeeId == employeeId && b.Year == DateTime.UtcNow.Year)
            .Select(b => new LeaveBalanceDto
            {
                Id = b.Id,
                EmployeeId = b.EmployeeId,
                EmployeeName = $"{b.Employee.FirstName} {b.Employee.LastName}",
                LeaveTypeId = b.LeaveTypeId,
                LeaveTypeName = b.LeaveType.Name,
                TotalDays = b.TotalDays,
                UsedDays = b.UsedDays,
                RemainingDays = b.RemainingDays,
                Year = b.Year
            }).ToListAsync();
    }

    public async Task CalculateAccruedLeavesAsync(int employeeId)
    {
        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null) return;

        var monthsWorked = (DateTime.UtcNow.Year - employee.HireDate.Year) * 12
            + DateTime.UtcNow.Month - employee.HireDate.Month;

        var accruedTypes = await _context.LeaveTypes.Where(t => t.IsAccrued && t.IsActive).ToListAsync();

        foreach (var type in accruedTypes)
        {
            // Default accrual rate: 1.25 days per month
            var accruedDays = (int)(monthsWorked * 1.25m);
            if (accruedDays > type.DefaultDays) accruedDays = type.DefaultDays;

            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeId == employeeId
                    && b.LeaveTypeId == type.Id
                    && b.Year == DateTime.UtcNow.Year);

            if (balance != null && balance.TotalDays != accruedDays)
            {
                balance.TotalDays = accruedDays;
                balance.LastUpdated = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<LeaveSettlement> CreateSettlementAsync(CreateSettlementDto dto)
    {
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(b => b.EmployeeId == dto.EmployeeId
                && b.LeaveTypeId == dto.LeaveTypeId
                && b.Year == DateTime.UtcNow.Year);

        if (balance == null)
            throw new KeyNotFoundException("Leave balance not found.");

        // Apply adjustment
        balance.TotalDays += dto.AdjustmentDays;
        if (balance.TotalDays < 0) balance.TotalDays = 0;
        balance.LastUpdated = DateTime.UtcNow;

        var settlement = new LeaveSettlement
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            AdjustmentDays = dto.AdjustmentDays,
            Reason = dto.Reason,
            ProcessedBy = "HR Admin" // In real app, get from current user
        };

        _context.LeaveSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        return settlement;
    }

    public async Task<List<SettlementResponseDto>> GetSettlementsAsync(int? employeeId = null)
    {
        var query = _context.LeaveSettlements
            .Include(s => s.Employee)
            .Include(s => s.LeaveType)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(s => s.EmployeeId == employeeId);

        return await query.OrderByDescending(s => s.SettlementDate)
            .Select(s => new SettlementResponseDto
            {
                Id = s.Id,
                EmployeeName = $"{s.Employee.FirstName} {s.Employee.LastName}",
                LeaveTypeName = s.LeaveType.Name,
                AdjustmentDays = s.AdjustmentDays,
                Reason = s.Reason,
                SettlementDate = s.SettlementDate,
                ProcessedBy = s.ProcessedBy
            }).ToListAsync();
    }

    public async Task<bool> HasOverlappingRequestsAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId = null)
    {
        var query = _context.LeaveRequests
            .Where(r => r.EmployeeId == employeeId
                && r.Status != LeaveStatus.Rejected
                && r.Status != LeaveStatus.Cancelled
                && ((r.StartDate <= startDate && r.EndDate >= startDate) ||
                    (r.StartDate <= endDate && r.EndDate >= endDate) ||
                    (r.StartDate >= startDate && r.EndDate <= endDate)));

        if (excludeRequestId.HasValue)
            query = query.Where(r => r.Id != excludeRequestId);

        return await query.AnyAsync();
    }

    public int CalculateBusinessDays(DateTime startDate, DateTime endDate)
    {
        int days = 0;
        DateTime current = startDate.Date;

        while (current <= endDate.Date)
        {
            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                days++;
            current = current.AddDays(1);
        }

        return days;
    }
}