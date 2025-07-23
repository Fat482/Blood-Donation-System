using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IEmailTempService
    {
        Task<IEnumerable<EmailTemplateDTO>> GetAllAsync();
        Task<EmailTemplateDTO?> GetByIdAsync(int id);
        Task<EmailTemplateDTO?> GetByNameAsync(string name);
        Task<EmailTemplateDTO> AddEmailAsync(CreateEmailTempDTO emailTemplate);
        Task<bool> UpdateEmailAsync(UpdateEmailTempDTO emailTemplate, string name);
        Task<bool> DeleteEmailAsync(int id);
    }
}
