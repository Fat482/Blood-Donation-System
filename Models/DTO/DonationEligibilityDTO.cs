using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class DonationEligibilityDTO
    {
        public bool CanDonateAgain { get; set; }
        public string? Message { get; set; }
        public DateTime? LastDonationDate { get; set; }
        public DateTime? NextEligibleDate { get; set; }
        public bool IsReminderSent { get; set; } 

    }
}