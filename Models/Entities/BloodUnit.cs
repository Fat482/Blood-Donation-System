using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class BloodUnit
{
    public int BloodUnitId { get; set; }

    public string BloodType { get; set; } = null!;

    public DateTime DonationDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    public int DonorId { get; set; }

    public string Status { get; set; } = null!;

    public string ComponentType { get; set; } = null!;
    public int Volume { get; set; }

    public virtual ICollection<BloodTransfusion> BloodTransfusions { get; set; } = new List<BloodTransfusion>();

    public virtual User Donor { get; set; } = null!;
    public int? ReservedForRequestId { get; set; }
    public virtual BloodRequest? ReservedForRequest { get; set; }
    public int Volumn { get; set; }

}
