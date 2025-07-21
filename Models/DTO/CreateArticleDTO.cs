using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{

    public class CreateArticleDTO
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200, ErrorMessage = "Title must not exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; } = null!;

        [MaxLength(50, ErrorMessage = "Category must not exceed 50 characters.")]
        public string? Category { get; set; }
    }
}   
