using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{

    public class RecipientRepository : IRecipientRepository
    {
        private readonly BloodDonationSystemContext _context;

        public RecipientRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        //public async Task<User?> GetUserByEmailAsync(string email) => await _context.Users
        //        .FirstOrDefaultAsync(u => u.Email == email);


        //public async Task AddUserAsync(User user)
        //{
        //    await _context.Users.AddAsync(user);
        //}

        //public async Task AddUserRoleAsync(UserRole userRole)
        //{
        //    await _context.UserRoles.AddAsync(userRole);
        //}

        //public async Task AddRecipientAsync(Recipient recipient)
        //{
        //    await _context.Recipients.AddAsync(recipient);
        //}

        //public async Task<bool> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync() > 0;
        //}

        public async Task<List<User>> GetAllRecipientsAsync()
        {
            return await _context.Users
                .Include(u => u.Recipient)
                .Include(u => u.UserRoles)
                .Where(u => u.UserRoles.Any(r => r.Role == "Recipient") && u.IsActive)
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
                .Where(r => r.User.FullName.ToLower().Contains(keyword) ||
                            r.User.Email.ToLower().Contains(keyword)  )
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
