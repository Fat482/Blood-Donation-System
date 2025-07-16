using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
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
