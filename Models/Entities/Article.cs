using System;
using System.Collections;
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
}
