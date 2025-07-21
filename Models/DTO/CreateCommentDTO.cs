namespace BloodDonationSupportSystem.Models.DTO
{
    public class CommentCreateDTO
    {
        public int ArticleId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
