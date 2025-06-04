namespace DuyBranch.Models.DTO
{
    public class ArticleDto
    {
        public int ArticleId { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int StaffId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Category { get; set; }
        public string StaffFullName { get; set; } = null!; // Chỉ lấy tên Staff thay vì toàn bộ object
    }
}
