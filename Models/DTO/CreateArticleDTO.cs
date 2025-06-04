using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{

    public class CreateArticleDto
    {
        [Required(ErrorMessage = "Tiêu đề là bắt buộc.")]
        [MaxLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự.")]
        public string Title { get; set; }

        public string Content { get; set; }

        [Required(ErrorMessage = "AuthorId là bắt buộc.")]
        public int StaffId { get; set; }
        public string? Category { get; set; }
    }
}
