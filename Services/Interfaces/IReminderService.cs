using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IReminderService
    {
        Task<DonationEligibilityDTO> CheckDonationReminderAsync(int userId);
    }
}
