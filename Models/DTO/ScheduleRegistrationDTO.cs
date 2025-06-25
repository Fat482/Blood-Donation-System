namespace DuyBranch.Models.DTO
{
    public class ScheduleRegistrationDTO
    {
        public int UserId { get; set; }
        public string Role { get; set; } = null!; 
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Location { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
