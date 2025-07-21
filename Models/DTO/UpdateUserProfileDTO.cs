namespace BloodDonationSupportSystem.Models.DTO
{
    public class UpdateUserProfileDTO
    {
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? BloodType { get; set; }
    }
}
