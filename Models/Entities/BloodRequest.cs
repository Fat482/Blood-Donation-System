using System;
using System.Collections.Generic;
using Org.BouncyCastle.Cms;

namespace DuyBranch.Models.Entities;

public partial class BloodRequest
{
    public int RequestId { get; set; }

    public int RecipientId { get; set; }

    public string BloodType { get; set; } = null!;

    public int Quantity { get; set; }

    public DateTime? RequestDate { get; set; }

    public string? Status { get; set; }

    public virtual Recipient Recipient { get; set; } = null!;
}