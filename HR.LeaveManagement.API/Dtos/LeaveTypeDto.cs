using System.ComponentModel.DataAnnotations;

namespace HR.LeaveManagement.API.Dtos
{
    public class LeaveTypeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DefaultDays { get; set; }

        public bool IsAccrued { get; set; }
    }

    public class CreateLeaveTypeDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public int DefaultDays { get; set; }

        public bool IsAccrued { get; set; }
    }
}
