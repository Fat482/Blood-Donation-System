using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    //public class LoginDTO
    //{
    //    public string Email { get; set; }
    //    public string Password { get; set; }
    //}

    public class LoginDTO
    {
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }
    }
}
