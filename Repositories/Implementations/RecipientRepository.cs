using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{

    public class RecipientRepository : IRecipientRepository
    {
        private readonly BloodDonationSystemContext _context;

        public RecipientRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<List<User>> GetAllRecipientsAsync()
        {
            return await _context.Users
                .Include(u => u.Recipient)
                .Include(u => u.UserRoles)
                .Where(u => u.UserRoles.Any(r => r.Role == "Recipient"))
                .ToListAsync();
        }


        public async Task<Recipient?> GetRecipientByUserIdAsync(int id)
        {
            return await _context.Recipients
                                 .Include(r => r.User)
                                 .FirstOrDefaultAsync(r => r.UserId == id);
        }

        public async Task<List<Recipient>> GetRecipientAsyncByKeyword(string keyword)
        {
          keyword = keyword?.Trim().ToLower() ?? string.Empty;
            return await _context.Recipients
                .Include(r => r.User)
                .Where(r => r.User.IsActive &&( r.User.FullName.ToLower().Contains(keyword) ||
                            r.User.Email.ToLower().Contains(keyword)))
                .ToListAsync();
        }

        public async Task<List<User>> GetAllRecipientsIsActiveAsync()
        {
            return await _context.Users
                .Include(u => u.Recipient)
                .Include(u => u.UserRoles)
                .Where(u => u.UserRoles.Any(r => r.Role == "Recipient") && u.IsActive)
                .ToListAsync();
        }
    }
}
