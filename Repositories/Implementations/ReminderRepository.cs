using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class ReminderRepository : IReminderRepository
    {
        private readonly BloodDonationSystemContext _context;

        public ReminderRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<Donor?> GetDonorByUserIdAsync(int userId)
        {
            return await _context.Donors
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<Reminder?> GetUnreadReminderByDonorIdAsync(int donorId)
        {
            return await _context.Reminders
                .FirstOrDefaultAsync(r => r.DonorId == donorId && r.IsRead == false);
        }

        public async Task AddReminderAsync(Reminder reminder)
        {
            await _context.Reminders.AddAsync(reminder);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
