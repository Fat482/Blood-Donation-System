using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Donor
{
    public int DonorId { get; set; }

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string BloodType { get; set; } = null!;

    public DateOnly? LastDonationDate { get; set; }

    public string? PasswordHash { get; set; }

    public virtual ICollection<BloodUnit> BloodUnits { get; set; } = new List<BloodUnit>();

    public virtual ICollection<DonationProcess> DonationProcesses { get; set; } = new List<DonationProcess>();

    public virtual ICollection<HealthScreening> HealthScreenings { get; set; } = new List<HealthScreening>();

    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
