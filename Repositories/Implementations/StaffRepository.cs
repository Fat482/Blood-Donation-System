using DuyBranch.Data;
using DuyBranch.Models.DTO;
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

        public async Task<List<StaffDTO>> GetAllStaffAsync()
        {
            return await _context.Users
                .Where(u =>
                    u.UserRoles.Any(r => r.Role == "Staff") &&
                    u.Staff != null &&
                    u.Staff.Position != "Admin"
                )
                .Select(u => new StaffDTO
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Position = u.Staff.Position
                })
                .ToListAsync();

        }
    }
}
