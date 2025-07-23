namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodUnitCreateDTO
    {
        public string BloodType { get; set; } = null!;
        public DateTime DonationDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DonorId { get; set; }
        public string ComponentType { get; set; } = "Whole Blood";
    }
}
