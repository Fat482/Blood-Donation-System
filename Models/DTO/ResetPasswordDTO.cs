namespace BloodDonationSupportSystem.Models.DTO
{
    public class ResetPasswordDTO
    {
        public string EmailOrPhone { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
    }
}
