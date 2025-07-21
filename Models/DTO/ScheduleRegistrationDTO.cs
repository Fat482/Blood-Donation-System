namespace BloodDonationSupportSystem.Models.DTO
{
    public class ScheduleRegistrationDTO
    {
        public string Role { get; set; } = null!; 
        public DateOnly Date { get; set; }
        public string Shift { get; set; }
        public string Location { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
