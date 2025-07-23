namespace BloodDonationSupportSystem.Models.DTO
{
    public class LoginResponseDTO : BaseLoginResponseDTO
    {
        public string? BloodType { get; set; }
        public string? StaffPosition { get; set; }
    }

}
