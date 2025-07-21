using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class BloodTransfusion
{
    public int TransfusionId { get; set; }

    public int RequestId { get; set; }

    public int RecipientId { get; set; }

    public int BloodUnitId { get; set; }

    public DateTime TransfusionDate { get; set; }

    public int StaffId { get; set; }

    public string? Notes { get; set; }

    public virtual BloodUnit BloodUnit { get; set; } = null!;

    public virtual User Recipient { get; set; } = null!;

    public virtual BloodRequest Request { get; set; } = null!;

    public virtual User Staff { get; set; } = null!;
}
