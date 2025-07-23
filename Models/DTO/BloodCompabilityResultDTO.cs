namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodCompatibilityResultDTO
    {
        public List<BloodCompatibilityDTO> CanDonateToList { get; set; } = new();
        public List<BloodCompatibilityDTO> CanReceiveFromList { get; set; } = new();
    }
}
