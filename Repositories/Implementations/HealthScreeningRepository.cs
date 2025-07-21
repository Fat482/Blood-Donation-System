using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class HealthScreeningRepository : IHealthScreeningRepository
    {
        private readonly BloodDonationSystemContext _context;
        public HealthScreeningRepository(BloodDonationSystemContext context) => _context = context;

        public async Task AddAsync(HealthScreening screening)
        {
            await _context.Set<HealthScreening>().AddAsync(screening);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync() // Implement phương thức này
        {
            await _context.SaveChangesAsync();
        }
    }
}
