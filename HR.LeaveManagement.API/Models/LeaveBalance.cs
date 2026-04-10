namespace HR.LeaveManagement.API.Models
{
    public class LeaveBalance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;

        public int TotalDays { get; set; } // Total allocated
        public int UsedDays { get; set; } // Days used
        public int RemainingDays => TotalDays - UsedDays; // Calculated

        public int Year { get; set; } // Year for which balance applies

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
