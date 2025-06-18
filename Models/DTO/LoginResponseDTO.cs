namespace DuyBranch.Models.DTO
{
    public class LoginResponseDTO
    {
        public string?  Email { get; set; }
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? BloodType { get; set; } = null!;
        public string? Role { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? StaffPosition { get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
    }
}
