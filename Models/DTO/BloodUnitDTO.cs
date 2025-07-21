namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodUnitDTO
    {
        public int BloodUnitId { get; set; }
        public string BloodType { get; set; } = null!;
        public string ComponentType { get; set; } = null!;
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = null!;
        public DateTime DonationDate { get; set; }
        public string DonorFullName { get; set; } = null!;
        public string? DonorEmail { get; set; }
    }
}
