namespace BloodDonationSupportSystem.Models.DTO
{
    public class DonorResultDTO
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = null!;
        public string? Phone { get; set; } 
        public string BloodType { get; set; } = null!;
        public DateTime? LastDonationDate { get; set; }
        public decimal DistanceInKm { get; set; }

    }
}
