using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class Schedule
{
    public int ScheduleId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string Type { get; set; } = null!;

    public int? DonorId { get; set; }

    public int? RecipientId { get; set; }

    public int? StaffId { get; set; }

    public string Status { get; set; } = null!;

    public string? Location { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<DonationProcess> DonationProcesses { get; set; } = new List<DonationProcess>();

    public virtual User? Donor { get; set; }

    public virtual User? Recipient { get; set; }

    public virtual User? Staff { get; set; } = null!;
}
