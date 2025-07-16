namespace DuyBranch.Models.DTO
{
    public class ScheduleRegistrationDTO
    {
        public int UserId { get; set; }
        public string Role { get; set; } = null!; 
        public DateOnly Date { get; set; }
        public string Shift { get; set; } // "Morning", "Afternoon", "Night"
        public string Location { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
