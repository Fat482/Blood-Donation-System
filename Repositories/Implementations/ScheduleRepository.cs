using System.Collections;
using System.Collections.Generic;
using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly BloodDonationSystemContext _context;
        public ScheduleRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        
        public async Task<bool> IsScheduleConflictAsync(int userId, DateOnly date, TimeOnly start, TimeOnly end)
        {
            return await _context.Schedules.AnyAsync(s =>
                        (s.DonorId == userId || s.RecipientId == userId) &&
                        s.Date == date &&
                        ((s.StartTime <= start && start < s.EndTime) || (s.StartTime < end && end <= s.EndTime))
             );
        }
        public async Task AddScheduleAsync(Schedule schedule)
        {
            await _context.Schedules.AddAsync(schedule);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        
    }
}
