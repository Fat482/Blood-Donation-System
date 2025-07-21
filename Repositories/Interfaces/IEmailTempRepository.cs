using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IEmailTempRepository
    {
        Task<IEnumerable<EmailTemplate>> GetAllAsync();
        Task<EmailTemplate?> GetByIdAsync(int id);
        Task<EmailTemplate?> GetByNameAsync(string name);
        Task AddEmailAsync(EmailTemplate emailTemplate);
        Task UpdateEmailAsync(EmailTemplate emailTemplate);
        Task DeleteEmailAsync(int id);
    }
}
