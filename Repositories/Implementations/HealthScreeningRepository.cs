using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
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
