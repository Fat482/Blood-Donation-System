using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class BloodTransfusionRepository : IBloodTransfusionRepository
    {

        private readonly BloodDonationSystemContext _context;
        public BloodTransfusionRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task AddBloodTransfusionAsync(BloodTransfusion transfusion)
        {
            await _context.BloodTransfusions.AddAsync(transfusion);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BloodTransfusion>> GetAllAsync()
        {
            return await _context.BloodTransfusions
                .Include(x => x.Recipient)
                .Include(x => x.Staff)
                .Include(x => x.BloodUnit)
                .ToListAsync();
        }

        public async Task<BloodTransfusion?> GetByIdAsync(int id)
        {
            return await _context.BloodTransfusions
                .Include(x => x.Recipient)
                .Include(x => x.Staff)
                .Include(x => x.BloodUnit)
                .FirstOrDefaultAsync(x => x.TransfusionId == id);
        }
    }
}
