using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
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
            return await _context.BloodRequests.Include(x => x.Recipient).FirstOrDefaultAsync(x => x.RequestId == id);
        }
        public async Task<List<BloodRequest>> GetAllBloodRequestsAsync()
        {
            return await _context.BloodRequests
                .Include(x => x.Recipient).ToListAsync();
        }
        public async Task<BloodRequest?> CreateBloodRequestAsync(BloodRequest bloodRequest)
        {
            await _context.BloodRequests.AddAsync(bloodRequest);
            await _context.SaveChangesAsync();
            return await _context.BloodRequests
               .Include(r => r.Recipient)
               .FirstOrDefaultAsync(r => r.RequestId == bloodRequest.RequestId);
        }
        public async Task CancelBloodRequestAsync(int id)
        {
            var request = await _context.BloodRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = "Cancelled";
                _context.BloodRequests.Update(request);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateBloodRequestAsync(int id, BloodRequest request)
        {
            var existing = await _context.BloodRequests.FindAsync(id);
            if (existing != null)
            {
                existing.Status = request.Status;
                existing.Description = request.Description;
                existing.Quantity = request.Quantity;
                existing.EmergencyLevel = request.EmergencyLevel;
                existing.BloodType = request.BloodType;
                existing.IsAvailable = request.IsAvailable;
                existing.RequestDate = request.RequestDate;

                await _context.SaveChangesAsync();
            }
        }

        public async Task<User?> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<List<BloodRequest>> GetPendingRequestsAsync()
        {
            return await _context.BloodRequests
                .Where(r => r.Status == "Pending")
                .Include(r => r.Recipient)
                .ToListAsync();

        }

    }
}
