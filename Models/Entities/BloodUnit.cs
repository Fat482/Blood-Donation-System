using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class BloodUnit
{
    public int BloodUnitId { get; set; }

    public string BloodType { get; set; } = null!;

    public DateOnly DonationDate { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public int DonorId { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<BloodTransfusion> BloodTransfusions { get; set; } = new List<BloodTransfusion>();

    public virtual User Donor { get; set; } = null!;
<<<<<<< HEAD
}
=======
}
>>>>>>> giang
