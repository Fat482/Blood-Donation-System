using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class BloodInventory
{
    public string BloodType { get; set; } = null!;

    public int? UnitsAvailable { get; set; }
}
