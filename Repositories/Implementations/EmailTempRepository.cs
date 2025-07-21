using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class EmailTempRepository : IEmailTempRepository
    {
        private readonly BloodDonationSystemContext _context;
        public EmailTempRepository (BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task AddEmailAsync(EmailTemplate emailTemplate)
        {
            _context.EmailTemplates.Add(emailTemplate);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmailAsync(int id)
        {
            var tpl = _context.EmailTemplates.FirstOrDefault(x => x.Id == id);
            if (tpl != null)
            {
                _context.EmailTemplates.Remove(tpl);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<EmailTemplate>> GetAllAsync()
        {
            return await _context.EmailTemplates.AsNoTracking().ToListAsync();
        }

        public async Task<EmailTemplate?> GetByIdAsync(int id)
        {
            return await _context.EmailTemplates.AsNoTracking().FirstAsync(x => x.Id == id);
        }

        public async Task<EmailTemplate?> GetByNameAsync(string name)
        {
            return await _context.EmailTemplates.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task UpdateEmailAsync(EmailTemplate emailTemplate)
        {
            _context.EmailTemplates.Update(emailTemplate);
            await _context.SaveChangesAsync();
        }
    }
}
