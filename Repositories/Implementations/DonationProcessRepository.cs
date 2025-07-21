using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class DonationProcessRepository : IDonationProcessRepository
    {
        private readonly BloodDonationSystemContext _context;
        public DonationProcessRepository(BloodDonationSystemContext context) => _context = context;

        public async Task AddAsync(DonationProcess donation)
        {
            await _context.Set<DonationProcess>().AddAsync(donation);
            await _context.SaveChangesAsync();
        }
    }
}
