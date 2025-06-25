using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class StaffRepository : IStaffRepository
    {
        private readonly BloodDonationSystemContext _context;

        public StaffRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<Staff?> GetByIdAsync(int userId)
        {
            return await _context.Staffs
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<bool> IsAdminAsync(int userId)
        {
            return await _context.Staffs
                .AnyAsync(s => s.UserId == userId && s.Position == "Admin");
        }
    }
}
