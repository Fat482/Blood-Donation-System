using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Article
{
    public int ArticleId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? Category { get; set; }

    public virtual User User { get; set; } = null!;

    public string Status { get; set; } = "Pending";
    public bool IsActive { get; set; } = true;
    public int? ApprovedBy { get; set; }
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

}
