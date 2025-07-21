

namespace BloodDonationSupportSystem.Models.DTO
{
    public class UpdateArticleDTO
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Status { get; set; }
    }

}
