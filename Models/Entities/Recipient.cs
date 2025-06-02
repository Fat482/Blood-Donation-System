using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Recipient
{
    public int RecipientId { get; set; }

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

    public string? MedicalCondition { get; set; }

    public string? PasswordHash { get; set; }

    public virtual ICollection<BloodRequest> BloodRequests { get; set; } = new List<BloodRequest>();

    public virtual ICollection<BloodTransfusion> BloodTransfusions { get; set; } = new List<BloodTransfusion>();
}
