using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class DonorRepository : IDonorRepository
    {
        private readonly BloodDonationSystemContext _context;

        public DonorRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<List<DateOnly>?> GetDonationHistory(int id)
        {
            var user = await _context.Users
            .Include(u => u.DonationProcessDonors)
            .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null || user.DonationProcessDonors == null)
                return null;

            var donationDates = user.DonationProcessDonors
                .Select(dp => dp.DonationDate)
                .ToList();

            return donationDates;
        }
    }
}
