using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Recipient
{
    public int UserId { get; set; }

    public string BloodType { get; set; } = null!;

    public string? MedicalCondition { get; set; }

    public virtual User User { get; set; } = null!;
<<<<<<< HEAD
}
=======
}
>>>>>>> giang
