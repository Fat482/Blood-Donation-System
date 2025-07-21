namespace BloodDonationSupportSystem.Models.DTO
{
    public class WorkshiftDetailDTO
    {
        public DateOnly Date { get; set; }
        public string Shift { get; set; } = null!;
        public string Location { get; set; } = null!;

        public StaffDTO? Doctor { get; set; }
        public List<StaffDTO> Nurses { get; set; } = new();
    }
}
