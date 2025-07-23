using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class Staff
{
    public int UserId { get; set; }

    public string? Position { get; set; }

    public virtual User User { get; set; } = null!;
}
