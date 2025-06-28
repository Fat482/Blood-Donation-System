namespace DuyBranch.Models.DTO
{
    public class UpdateUserProfileDTO
    {
        public string FullName { get; set; } = null!;
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
    }
}
