namespace DuyBranch.Models.DTO
{
    public class ArticleUpdateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Category { get; set; } = null!;
        public int StaffId { get; set; }
    }

}
