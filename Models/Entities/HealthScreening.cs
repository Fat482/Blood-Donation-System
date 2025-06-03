using System;
using System.Collections;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class HealthScreening
{
    public int ScreeningId { get; set; }

    public int DonorId { get; set; }

    public DateTime ScreeningDate { get; set; }

    public int StaffId { get; set; }

    public string Result { get; set; } = null!;

    public string? BloodPressure { get; set; }

    public decimal? HemoglobinLevel { get; set; }

    public decimal? Weight { get; set; }

    public string? Notes { get; set; }

    public virtual Donor Donor { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;
}