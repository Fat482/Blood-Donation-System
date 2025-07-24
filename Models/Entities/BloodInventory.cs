using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class BloodInventory
{
    public string BloodType { get; set; } = null!;

    public string ComponentType { get; set; } = null!;

    public int? UnitsAvailable { get; set; }

    public int? TotalVolumeMl { get; set; }

    public DateOnly? NearestExpiryDate { get; set; }

}
