using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Models.Enums;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class BloodRequestRepository : IBloodRequestRepository
    {
        private readonly BloodDonationSystemContext _context;
        public BloodRequestRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<BloodRequest?> GetBloodRequestByIdAsync(int id)
        {
            return await _context.BloodRequests.Include(x => x.Recipient)
                .FirstOrDefaultAsync(x => x.RequestId == id);
        }
        public async Task<List<BloodRequest>> GetAllBloodRequestsAsync()
        {
            return await _context.BloodRequests
                .Include(x => x.Recipient)
                .ToListAsync();
        }
        public async Task<BloodRequest?> CreateBloodRequestAsync(BloodRequest bloodRequest)
        {
            await _context.BloodRequests.AddAsync(bloodRequest);
            await _context.SaveChangesAsync();
            return await _context.BloodRequests
               .Include(r => r.Recipient)
               .FirstOrDefaultAsync(r => r.RequestId == bloodRequest.RequestId);
        }
        public async Task DeleteBloodRequestAsync(int id)
        {
            var request = await _context.BloodRequests.FindAsync(id);
            if (request != null)
            {
                _context.BloodRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateBloodRequestAsync(int id, BloodRequest request)
        {
            var checkedRequest = await _context.BloodRequests.FindAsync(id);
            if (checkedRequest != null)
            {
                _context.BloodRequests.Update(request);
                await _context.SaveChangesAsync();
            }
        }
    }
}
