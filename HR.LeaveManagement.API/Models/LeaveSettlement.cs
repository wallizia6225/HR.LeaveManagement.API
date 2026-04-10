using System.ComponentModel.DataAnnotations;

namespace HR.LeaveManagement.API.Models
{
    public class LeaveSettlement
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;

        public int AdjustmentDays { get; set; } // Positive or negative

        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public DateTime SettlementDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string ProcessedBy { get; set; } = "System";
    }
}
