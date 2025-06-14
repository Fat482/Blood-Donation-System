using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonationService
    {
        Task<DonationReminderDTO> CheckDonationReminderAsync(int userId);
    }
}
