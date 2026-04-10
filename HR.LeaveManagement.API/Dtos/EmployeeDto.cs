namespace HR.LeaveManagement.API.Dtos
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
