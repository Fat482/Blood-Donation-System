namespace BloodDonationSupportSystem.Models.DTO
{
    public class BloodCompatibilityDTO
    {
        public string MyBloodType {  get; set; } = string.Empty;
        public string MatchWithBloodType { get; set;} = string.Empty;

        public bool IsRbcCompatible { get; set; } = false;
        public bool IsPLasmaCompatible { get; set; } = false;
        public bool IsPlateletsCompatible { get; set; } = false;
    }
}
