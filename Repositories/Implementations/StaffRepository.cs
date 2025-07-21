using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class StaffRepository : IStaffRepository
    {
        private readonly BloodDonationSystemContext _context;

        public StaffRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<List<User>> GetAllStaffAsync()
        {
            return await _context.Users
                .Include(u => u.Staff)
                .Include(u => u.UserRoles)
                .Where(u =>
                    u.UserRoles.Any(r => r.Role == "Staff") &&
                    u.Staff != null &&
                    u.Staff.Position != "Admin"
                )
                .ToListAsync();
        }
        public async Task<User?> GetStaffByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Staff)
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.UserId == id && u.Staff != null);
        }
        public async Task<List<User>> SearchStaffByEmailKeywordAsync(string keyword)
        {
            return await _context.Users
                .Include(u => u.Staff)
                .Where(u => u.Email.Contains(keyword) && u.Staff != null && u.IsActive)
                .ToListAsync();
        }
        public async Task<List<User>> SearchStaffByFullNameKeywordAsync(string keyword)
        {
            return await _context.Users
                .Include(u => u.Staff)
                .Where(u => u.FullName.Contains(keyword) && u.Staff != null && u.IsActive)
                .ToListAsync();
        }
        public async Task<bool> UpdateStaffAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteStaffAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .Include(u => u.Staff)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                return false;

            if (!user.UserRoles.Any(r => r.Role == "Staff"))
                return false;

            user.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
