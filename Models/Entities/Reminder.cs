using System;
using System.Collections.Generic;

namespace DuyBranch.Models.Entities;

public partial class Reminder
{
    public int ReminderId { get; set; }

    public int DonorId { get; set; }

    public string Message { get; set; } = null!;

    public DateTime ReminderDate { get; set; }

    public bool? IsRead { get; set; }

    public virtual User Donor { get; set; } = null!;
<<<<<<< HEAD
}
=======
}
>>>>>>> giang
