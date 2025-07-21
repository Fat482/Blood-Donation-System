using System;
using System.Collections.Generic;

namespace BloodDonationSupportSystem.Models.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Phone { get; set; }

    public string Email { get; set; } = null!;

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

    public virtual ICollection<BloodRequest> BloodRequests { get; set; } = new List<BloodRequest>();

    public virtual ICollection<BloodTransfusion> BloodTransfusionRecipients { get; set; } = new List<BloodTransfusion>();

    public virtual ICollection<BloodTransfusion> BloodTransfusionStaffs { get; set; } = new List<BloodTransfusion>();

    public virtual ICollection<BloodUnit> BloodUnits { get; set; } = new List<BloodUnit>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<DonationProcess> DonationProcessDonors { get; set; } = new List<DonationProcess>();

    public virtual ICollection<DonationProcess> DonationProcessStaffs { get; set; } = new List<DonationProcess>();

    public virtual Donor? Donor { get; set; }

    public virtual ICollection<HealthScreening> HealthScreeningDonors { get; set; } = new List<HealthScreening>();

    public virtual ICollection<HealthScreening> HealthScreeningStaffs { get; set; } = new List<HealthScreening>();

    public virtual Recipient? Recipient { get; set; }

    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

    public virtual ICollection<Schedule> ScheduleDonors { get; set; } = new List<Schedule>();

    public virtual ICollection<Schedule> ScheduleRecipients { get; set; } = new List<Schedule>();

    public virtual ICollection<Schedule> ScheduleStaffs { get; set; } = new List<Schedule>();

    public virtual Staff? Staff { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
