
namespace BloodDonationSupportSystem.Models.DTO
{
    public class ArticleDTO
    {
        public int ArticleId { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Category { get; set; }
        public string UserFullName { get; set; } = null!; 
        public string Status { get; set; }
        public string Role { get; set; } = "Member";
    }
}
