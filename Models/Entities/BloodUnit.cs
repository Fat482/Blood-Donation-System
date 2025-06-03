using System;
using System.Collections.Generic;
using System.Drawing;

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

    public virtual Donor Donor { get; set; } = null!;
}