using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    //public class RecipientRegisterDTO
    //{
    //    [Required]
    //    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    //    public string Password { get; set; } = string.Empty;

    //    [Required]
    //    public string Name { get; set; } = string.Empty;

    //    [Required]
    //    public DateOnly DateOfBirth { get; set; }

    //    public string? Gender { get; set; }

    //    [Required]
    //    [EmailAddress(ErrorMessage = "Invalid email format.")]
    //    public string Email { get; set; } = string.Empty;

    //    [Required]
    //    [Phone(ErrorMessage = "Invalid phone number.")]
    //    public string Phone { get; set; } = string.Empty;

    //    [Required]
    //    public string Address { get; set; } = string.Empty;

    //    public decimal? Longitude { get; set; }

    //    public decimal? Latitude { get; set; }

    //    [Required]
    //    public string BloodType { get; set; } = string.Empty;
    //    public string? MedicalCondition { get; set; }

    //}

    public class RecipientRegisterDTO
    {
        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [StringLength(int.MaxValue, ErrorMessage = "Password is too long.")]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(100, ErrorMessage = "FullName must not exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        [Required]
        public DateTime? DateOfBirth { get; set; } // Changed from DateOnly?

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

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        [Required]
        [StringLength(3, ErrorMessage = "BloodType must be 3 characters long (e.g., A+).")]
        [RegularExpression("^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid BloodType. Must be one of: A+, A-, B+, B-, AB+, AB-, O+, O-.")]
        public string BloodType { get; set; } = null!;

        [StringLength(255, ErrorMessage = "MedicalCondition must not exceed 255 characters.")]
        public string? MedicalCondition { get; set; }
    }
}
