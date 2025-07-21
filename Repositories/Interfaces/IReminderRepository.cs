using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IReminderRepository
    {
        Task<Donor?> GetDonorByUserIdAsync(int userId);
        Task<Reminder?> GetUnreadReminderByDonorIdAsync(int donorId);
        Task AddReminderAsync(Reminder reminder);
        Task SaveChangesAsync();
    }
}
