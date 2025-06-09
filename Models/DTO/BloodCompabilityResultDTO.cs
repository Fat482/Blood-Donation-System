namespace DuyBranch.Models.DTO
{
    public class BloodCompabilityResultDTO
    {
        public List<BloodCompatibilityDTO> DonorsPair { get; set; } = new();
        public List<BloodCompatibilityDTO> RecipientPair { get; set; } = new();
    }
}
