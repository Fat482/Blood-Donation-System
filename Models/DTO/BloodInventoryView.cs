namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodInventoryView     
    {
        public string BloodType { get; set; } = null!;
        public string ComponentType { get; set; } = null!;
        public int UnitsAvailable { get; set; }
        public DateTime? NearestExpiryDate { get; set; }
    }
}
