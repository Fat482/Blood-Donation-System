using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class BloodCompatibility
{
    public string BloodTypeDonor { get; set; } = null!;

    public string BloodTypeRecipient { get; set; } = null!;

    public bool IsCompatible { get; set; }
}
