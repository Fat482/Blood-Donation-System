using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DuyBranch.Models.Entities
{
    [Table("Comment")]
    public class Comment
    {
        public int CommentId { get; set; }
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public virtual Article Article { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
