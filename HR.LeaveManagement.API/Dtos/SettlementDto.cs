using System.ComponentModel.DataAnnotations;

namespace HR.LeaveManagement.API.Dtos
{
    public class CreateSettlementDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        public int AdjustmentDays { get; set; } // Can be negative

        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;
    }

    public class SettlementResponseDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public int AdjustmentDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime SettlementDate { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
    }
}
