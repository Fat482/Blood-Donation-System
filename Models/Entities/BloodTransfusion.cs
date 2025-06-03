using System;
using System.Collections;
using System.Collections.Generic;
using Org.BouncyCastle.Cms;

namespace DuyBranch.Models.Entities;

public partial class BloodTransfusion
{
    public int TransfusionId { get; set; }

    public int RecipientId { get; set; }

    public int BloodUnitId { get; set; }

    public DateOnly TransfusionDate { get; set; }

    public int StaffId { get; set; }

    public string? Notes { get; set; }

    public virtual BloodUnit BloodUnit { get; set; } = null!;

    public virtual Recipient Recipient { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;
}