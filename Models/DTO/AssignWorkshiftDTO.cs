namespace BloodDonationSupportSystem.Models.DTO
{
    public class AssignWorkshiftDTO
    {
        public int StaffId { get; set; }
        public DateOnly Date { get; set; }
        public string Shift { get; set; } = null!;
        public string Location { get; set; } = null!;
    }

}
