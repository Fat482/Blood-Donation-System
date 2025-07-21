namespace BloodDonationSupportSystem.Models.DTO
{
    public class HealthScreeningDTO
    {
        public int DonorId { get; set; }
        public int StaffId { get; set; }
        public string Result { get; set; } = null!;
        public string? BloodPressure { get; set; }
        public decimal? HemoglobinLevel { get; set; }
        public decimal? Weight { get; set; }
        public string? Notes { get; set; }
    }
}
