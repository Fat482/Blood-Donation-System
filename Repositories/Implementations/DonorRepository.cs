using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class DonorRepository : IDonorRepository
    {
        private readonly BloodDonationSystemContext _context;

        public DonorRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        //public async Task<List<DateTime>?> GetDonationHistory(int id)
        //{
        //    var user = await _context.Users
        //    .Include(u => u.DonationProcess)
        //    .FirstOrDefaultAsync(u => u.UserId == id);

        //    if (user == null || user.DonationProcess == null)
        //        return null;

        //    var donationDates = user.DonationProcess
        //        .Select(dp => dp.DonationDate)
        //        .ToList();

        //    return donationDates;
        //}

        //public async Task<User?> GetUserByEmailAsync(string email)
        //{
        //    return await _context.Users
        //        .FirstOrDefaultAsync(u => u.Email == email);
        //}

        //public async Task AddUserAsync(User user)
        //{
        //    await _context.Users.AddAsync(user);
        //}

        //public async Task AddUserRoleAsync(UserRole userRole)
        //{
        //    await _context.UserRoles.AddAsync(userRole);
        //}

        //public async Task AddDonorAsync(Donor donor)
        //{
        //    await _context.Donors.AddAsync(donor);
        //}

        //public async Task<bool> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync() > 0;
        //}

    }
}
