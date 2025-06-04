using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    //public class RecipientRepository : IRecipientRepository
    //{
    //    private readonly BloodDonationSystemContext _context;
    //    public RecipientRepository(BloodDonationSystemContext context)
    //    {
    //        _context = context;
    //    }

    //    public async Task AddAsync(Recipient recipient)
    //    {
    //        await _context.Recipients.AddAsync(recipient);
    //    }

    //    public async Task<Recipient?> GetRecipientByEmailAsync(string email)
    //    {
    //        return await _context.Recipients.FirstOrDefaultAsync(recipient => recipient.Email == email);
    //    }

    //    public async Task<Recipient?> GetRecipientByIdAsync(int id)
    //    {
    //        return await _context.Recipients
    //            .FirstOrDefaultAsync(recipient => recipient.RecipientId == id);
    //    }

    //    public async Task<bool> SaveChangesAsync()
    //    {
    //        return await _context.SaveChangesAsync() > 0;
    //    }
    //}

    public class RecipientRepository : IRecipientRepository
    {
        private readonly BloodDonationSystemContext _context;

        public RecipientRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddUserRoleAsync(UserRole userRole)
        {
            await _context.UserRoles.AddAsync(userRole);
        }

        public async Task AddRecipientAsync(Recipient recipient)
        {
            await _context.Recipients.AddAsync(recipient);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
