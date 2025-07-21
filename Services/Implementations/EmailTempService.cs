using DocumentFormat.OpenXml.Wordprocessing;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class EmailTempService : IEmailTempService
    {
        private readonly IEmailTempRepository _emailRepository;
        public EmailTempService(IEmailTempRepository emailTempRepository)
        {
            _emailRepository = emailTempRepository;
        }
        public async Task<EmailTemplateDTO> AddEmailAsync(CreateEmailTempDTO emailTemplate)
        {
            var existing = await _emailRepository.GetByNameAsync(emailTemplate.Name);
            if (existing != null)
            {
                throw new InvalidOperationException("Tên mẫu đã tồn tại.");
            }
            var entity = new EmailTemplate
            {
                Name = emailTemplate.Name,
                Subject = emailTemplate.Subject,
                Body = emailTemplate.Body,
                CreatedAt = DateTime.UtcNow
            };

            await _emailRepository.AddEmailAsync(entity);

            return new EmailTemplateDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Subject = entity.Subject,
                Body = entity.Body,
            };
        }

        public async Task<bool> DeleteEmailAsync(int id)
        {
            var entity = await _emailRepository.GetByIdAsync(id);
            if(entity == null) return false;
            await _emailRepository.DeleteEmailAsync(id);
            return true;
        }

        public async Task<IEnumerable<EmailTemplateDTO>> GetAllAsync()
        {
            var entity = await _emailRepository.GetAllAsync();
            if (entity == null) return null;
            return entity.Select(x => new EmailTemplateDTO {
                Id = x.Id,
                Name = x.Name,
                Subject = x.Subject,
                Body = x.Body,
            });
        }

        public async Task<EmailTemplateDTO?> GetByIdAsync(int id)
        {
            var entity = await _emailRepository.GetByIdAsync(id);
            if (entity == null) return null;
            return new EmailTemplateDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Subject = entity.Subject,
                Body = entity.Body
            };
        }

        public async Task<EmailTemplateDTO?> GetByNameAsync(string name)
        {
            var entity = await _emailRepository.GetByNameAsync(name);
            if (entity == null) return null;
            return new EmailTemplateDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Subject = entity.Subject,
                Body = entity.Body
            };
        }

        public async Task<bool> UpdateEmailAsync(UpdateEmailTempDTO emailTemplate, string name)
        {
            var entity = await _emailRepository.GetByNameAsync(name);
            if(entity==null) return false;
            entity.Subject = emailTemplate.Subject;
            entity.Body = emailTemplate.Body;
            entity.UpdatedAt = DateTime.Now;
            await _emailRepository.UpdateEmailAsync(entity);
            return true;
        }
    }
}
