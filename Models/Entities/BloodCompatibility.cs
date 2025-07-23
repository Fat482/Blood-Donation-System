using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class BloodCompatibility
{
    public string BloodTypeDonor { get; set; } = null!;

    public string BloodTypeRecipient { get; set; } = null!;

    public bool IsCompatible { get; set; }

    public bool IsPlasmaCompatible { get; set; }

    public bool IsPlateletsCompatible { get; set; }
}
