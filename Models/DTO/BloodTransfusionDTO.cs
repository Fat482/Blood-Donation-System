namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodTransfusionDTO
    {
        public int TransfusionId { get; set; }
        public int RecipientId { get; set; }
        public string RecipientFullName { get; set; } = string.Empty;
        public int BloodUnitId { get; set; }
        public string BloodType { get; set; } = string.Empty;
        public DateTime TransfusionDate { get; set; }
        public int StaffId { get; set; }
        public string StaffFullName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
