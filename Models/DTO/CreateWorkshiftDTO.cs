namespace BloodDonationSupportSystem.Models.DTO
{
    public class CreateWorkshiftDTO
    {
        public DateOnly Date { get; set; }
        public string Shift { get; set; } = null!;
        public string Location { get; set; } = null!; 
        public string? Notes { get; set; }
    }

}
