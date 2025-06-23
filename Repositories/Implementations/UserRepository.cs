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

        public async Task AddDonorAsync(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
        }

        public async Task AddRecipientAsync(Recipient recipient)
        {
            await _context.Recipients.AddAsync(recipient);
        }

        public async Task AddStaffAsync(Staff staff)
        {
            await _context.Staffs.AddAsync(staff);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddUserRoleAsync(UserRole userRole)
        {
            await _context.UserRoles.AddAsync(userRole);
        }

        public async Task<Donor?> GetDonorByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Donor) 
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Donor;
        }

        public async Task<Recipient?> GetRecipientByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Recipient) 
                .FirstOrDefaultAsync(u => u.Email == email);
            return user?.Recipient;
        }

        public async Task<Staff?> GetStaffByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Staff) 
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Staff;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
