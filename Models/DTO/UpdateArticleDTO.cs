using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class UpdateArticleDTO
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Category { get; set; } = null!;
        public ArticleStatusEnum Status { get; set; }
    }

}
