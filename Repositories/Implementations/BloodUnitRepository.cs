using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class BloodUnitRepository : IBloodUnitRepository
    {
        private readonly BloodDonationSystemContext _context;

        public BloodUnitRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BloodUnit unit)
        {
            _context.BloodUnits.Add(unit);
            Console.WriteLine($"[ADD UNIT] BloodType: {unit.BloodType}, DonorID: {unit.DonorId}");
            var affected = await _context.SaveChangesAsync();
            Console.WriteLine($"[SAVE] Rows affected: {affected}");
        }

        public Task<BloodUnit?> GetByIdAsync(int id)
        {
            return _context.BloodUnits
                .FirstOrDefaultAsync(u => u.BloodUnitId == id);
        }
        public async Task<List<BloodUnit>> GetByBloodTypeAsync(string bloodType)
        {
            return await _context.BloodUnits
                .Where(b => b.BloodType == bloodType && b.Status == "Available")
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();
        }


        public async Task<List<BloodInventory>> GetInventoryAsync()
        {
            return await _context.BloodInventories
            .Select(x => new BloodInventory
            {
                BloodType = x.BloodType,
                ComponentType = x.ComponentType,
                UnitsAvailable = x.UnitsAvailable,
                NearestExpiryDate = x.NearestExpiryDate
            }).ToListAsync();
        }

        public async Task<List<BloodUnit>> GetUnitsToExpireAsync(int expiryDays)
        {
            var today = DateTime.Today;
            return await _context.BloodUnits
                .Where(x => x.Status == "Available" &&
                            x.DonationDate.AddDays(expiryDays) < today)
                .ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
