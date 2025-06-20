using System.Collections;
using System.Collections.Generic;
using DuyBranch.Data;
using DuyBranch.Models.DTO;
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

        public Task<List<Staff>> GetAllStaffAsync()
        {
            return _context.Staffs.ToListAsync();
        }

        public Task<bool> IsStaffBusyAsync(int staffId, DateOnly date, TimeOnly start, TimeOnly end)
        {
            return _context.Schedules.AnyAsync(s =>
                s.StaffId == staffId &&
                s.Date == date &&
                (
                    (start >= s.StartTime && start < s.EndTime) ||
                    (end > s.StartTime && end <= s.EndTime) ||
                    (start <= s.StartTime && end >= s.EndTime)
                ));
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

        public async Task<List<ScheduleDTO>> GetAllSchedulesAsync()
        {
            return await _context.Schedules
                .Include(s => s.Donor)
                .Include(s => s.Recipient)
                .Select(s => new ScheduleDTO
                {
                    DonorName = s.Donor.FullName,     // hoặc s.Donor.Name
                    RecipientName = s.Recipient.FullName,
                    Date = s.Date
                })
                .ToListAsync();
        }
    }
}
