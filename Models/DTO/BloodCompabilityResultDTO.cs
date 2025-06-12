namespace DuyBranch.Models.DTO
{
    public class BloodCompabilityResultDTO
    {
        public List<BloodCompatibilityDTO> CanDonateToList { get; set; } = new();
        public List<BloodCompatibilityDTO> CanReceiveFromList { get; set; } = new();
    }
}
