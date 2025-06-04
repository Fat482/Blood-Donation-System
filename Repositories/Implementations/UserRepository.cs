using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    //public class UserRepository : IUserRepository
    //{
    //    private readonly BloodDonationSystemContext _context;

    //    public UserRepository(BloodDonationSystemContext context)
    //    {
    //        _context = context;
    //    }

    //    public async Task<Donor?> GetDonorByEmailAsync(string email)
    //    {
    //        return await _context.Donors.FirstOrDefaultAsync(d => d.Email == email);
    //    }
    //    public async Task<Recipient?> GetRecipientByEmailAsync(string email)
    //    {
    //        return await _context.Recipients.FirstOrDefaultAsync(r => r.Email == email);
    //    }
    //    public async Task<Staff?> GetStaffByEmailAsync(string email)
    //    {
    //        return await _context.Staffs.FirstOrDefaultAsync(s => s.Email == email);
    //    }
    //}

    public class UserRepository : IUserRepository
    {
        private readonly BloodDonationSystemContext _context;

        public UserRepository(BloodDonationSystemContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Donor?> GetDonorByEmailAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }

            var user = await _context.Users
                .Include(u => u.Donor) // Include navigation property
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Donor;
        }

        public async Task<Recipient?> GetRecipientByEmailAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }

            var user = await _context.Users
                .Include(u => u.Recipient) // Include navigation property
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Recipient;
        }

        public async Task<Staff?> GetStaffByEmailAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }

            var user = await _context.Users
                .Include(u => u.Staff) // Include navigation property
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Staff;
        }
    }
}
