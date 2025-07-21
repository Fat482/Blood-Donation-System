 using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class BloodRequest
{
    public int RequestId { get; set; }

    public int RecipientId { get; set; }

    public string BloodType { get; set; } = null!;

    public int Quantity { get; set; }

    public DateTime RequestDate { get; set; }

    public string Status { get; set; } = null!;

    public string EmergencyLevel { get; set; } = null!;

    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
    public virtual User? Recipient { get; set; }
    public string BloodComponentType { get; set; } = string.Empty; 
    public int RequestBy { get; set; }
    public virtual ICollection<BloodTransfusion> BloodTransfusions { get; set; }

}
