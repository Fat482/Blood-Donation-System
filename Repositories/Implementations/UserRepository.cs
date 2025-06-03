using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly BloodDonationSystemContext _context;

        public UserRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<Donor?> GetDonorByEmailAsync(string email)
        {
            return await _context.Donors.FirstOrDefaultAsync(d => d.Email == email);
        }
        public async Task<Recipient?> GetRecipientByEmailAsync(string email)
        {
            return await _context.Recipients.FirstOrDefaultAsync(r => r.Email == email);
        }
        public async Task<Staff?> GetStaffByEmailAsync(string email)
        {
            return await _context.Staffs.FirstOrDefaultAsync(s => s.Email == email);
        }
    }
}
