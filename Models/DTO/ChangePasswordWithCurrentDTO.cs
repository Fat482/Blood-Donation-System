namespace BloodDonationSupportSystem.Models.DTO
{
    public class ChangePasswordWithCurrentDTO
    {
        public string Email { get; set; } = null!;
        public string CurrentPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
    }
}
