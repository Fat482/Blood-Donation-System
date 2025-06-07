using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Donor
{
    public int UserId { get; set; }

    public string BloodType { get; set; } = null!;

    public DateTime? LastDonationDate { get; set; }

    public virtual User User { get; set; } = null!;
<<<<<<< HEAD
}
=======
}
>>>>>>> giang
