using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Staff
{
    public int StaffId { get; set; }

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Position { get; set; }

    public string? Role { get; set; }

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

    public virtual ICollection<BloodTransfusion> BloodTransfusions { get; set; } = new List<BloodTransfusion>();

    public virtual ICollection<DonationProcess> DonationProcesses { get; set; } = new List<DonationProcess>();

    public virtual ICollection<HealthScreening> HealthScreenings { get; set; } = new List<HealthScreening>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
