using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

namespace DuyBranch.Models.Entities;

public partial class DonationProcess
{
    public int DonationId { get; set; }

    public int DonorId { get; set; }

    public int? ScheduleId { get; set; }

    public DateOnly DonationDate { get; set; }

    public int Volume { get; set; }

    public int StaffId { get; set; }
    public string? Notes { get; set; }

    public virtual Donor Donor { get; set; } = null!;

    public virtual Schedule? Schedule { get; set; }

    public virtual Staff Staff { get; set; } = null!;
}