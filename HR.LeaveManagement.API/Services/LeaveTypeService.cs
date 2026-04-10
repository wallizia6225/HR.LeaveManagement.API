using HR.LeaveManagement.API.Data;
using HR.LeaveManagement.API.Dtos;
using HR.LeaveManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.API.Services
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly LeaveManagementDbContext _context;

        public LeaveTypeService(LeaveManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<LeaveTypeDto>> GetAllAsync()
        {
            return await _context.LeaveTypes
                .Where(x => x.IsActive)
                .Select(x => new LeaveTypeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    DefaultDays = x.DefaultDays,
                    IsAccrued = x.IsAccrued
                })
                .ToListAsync();
        }

        public async Task<LeaveTypeDto?> GetByIdAsync(int id)
        {
            return await _context.LeaveTypes
                .Where(x => x.Id == id)
                .Select(x => new LeaveTypeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    DefaultDays = x.DefaultDays,
                    IsAccrued = x.IsAccrued
                })
                .FirstOrDefaultAsync();
        }

        public async Task<LeaveTypeDto> CreateAsync(CreateLeaveTypeDto dto)
        {
            var entity = new LeaveType
            {
                Name = dto.Name,
                Description = dto.Description,
                DefaultDays = dto.DefaultDays,
                IsAccrued = dto.IsAccrued
            };

            _context.LeaveTypes.Add(entity);


            var leaveBalance = new LeaveBalance()
            {
                EmployeeId = 1,
                LeaveTypeId = entity.Id,
                LastUpdated = DateTime.UtcNow,
                TotalDays = dto.DefaultDays,
                UsedDays = 0,
                Year = DateTime.Now.Year
            };

            _context.LeaveBalances.Add(leaveBalance);
            await _context.SaveChangesAsync();

            return new LeaveTypeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                DefaultDays = entity.DefaultDays,
                IsAccrued = entity.IsAccrued
            };
        }

        public async Task<bool> UpdateAsync(int id, CreateLeaveTypeDto dto)
        {
            var entity = await _context.LeaveTypes.FindAsync(id);
            if (entity == null) return false;

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.DefaultDays = dto.DefaultDays;
            entity.IsAccrued = dto.IsAccrued;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.LeaveTypes.FindAsync(id);
            var leaveBalance = await _context.LeaveBalances.FirstOrDefaultAsync(x => x.LeaveTypeId == id);
            if (entity == null) return false;
            if(leaveBalance == null) return false;

            entity.IsActive = false;
            _context.LeaveBalances.Remove(leaveBalance);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}