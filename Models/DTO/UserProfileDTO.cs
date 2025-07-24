namespace BloodDonationSupportSystem.Models.DTO
{
    public class UserProfileDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public DateOnly? DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? BloodType { get; set; }
        public DateTime? LastDonationDate { get; set; }
        public List<DateOnly>? DonationHistory { get; set; }
        public string? Position { get; set; }
    }
}
