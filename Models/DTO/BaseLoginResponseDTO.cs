namespace BloodDonationSupportSystem.Models.DTO
{
    public abstract class BaseLoginResponseDTO
    {
        public string? Email { get; set; }
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Role { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
    }
}
