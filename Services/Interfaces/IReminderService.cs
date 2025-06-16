using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IReminderService
    {
        Task<DonationEligibilityDTO> CheckDonationReminderAsync(int userId);
    }
}
