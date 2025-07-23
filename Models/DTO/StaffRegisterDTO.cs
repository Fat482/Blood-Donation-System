using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class StaffRegisterDTO
    {
        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [StringLength(int.MaxValue, ErrorMessage = "Password is too long.")]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(100, ErrorMessage = "FullName must not exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        public DateOnly? DateOfBirth { get; set; }

        [StringLength(1, ErrorMessage = "Gender must be a single character.")]
        public string? Gender { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [Required]
        [Phone(ErrorMessage = "Invalid phone number.")]
        [StringLength(20, ErrorMessage = "Phone must not exceed 20 characters.")]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(255, ErrorMessage = "Address must not exceed 255 characters.")]
        public string Address { get; set; } = null!;

        [Required]
        public string District { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "Position must not exceed 50 characters.")]
        public string Position { get; set; } = null!;   
    }
}
