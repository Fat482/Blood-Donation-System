using DocumentFormat.OpenXml.Drawing;
using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly BloodDonationSystemContext _context;

        public ScheduleRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all schedules from the database, including related entities like Donor, Recipient, and Staff.
        /// </summary>
        /// <returns></returns>
        public async Task<List<ScheduleDTO>> GetAllSchedulesAsync()
        {
            return await _context.Schedules
                .Include(s => s.Donor)
                .Include(s => s.Recipient)
                .Include(s => s.Staff)
                .Select(s => new ScheduleDTO
                {
                    ScheduleId = s.ScheduleId,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Type = s.Type,
                    Location = s.Location,
                    Status = s.Status,
                    StaffId = s.StaffId,
                    DonorId = s.DonorId,
                    RecipientId = s.RecipientId,
                    StaffName = s.Staff != null ? s.Staff.FullName : null,
                    DonorName = s.Donor != null ? s.Donor.FullName : null,
                    RecipientName = s.Recipient != null ? s.Recipient.FullName : null,
                    Notes = s.Notes
                })
                .ToListAsync();
        }
        /// <summary>
        /// Retrieves workshifts by date, start time, end time, and location.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="location"></param>
        /// <returns></returns>
        public async Task<List<Schedule>> GetWorkshiftsByTimeAndLocationAsync(DateOnly date, TimeOnly start, TimeOnly end, string location)
        {
            return await _context.Schedules
                .Where(s =>
                    s.Date == date &&
                    s.StartTime <= start &&
                    s.EndTime >= end &&
                    s.Location.ToLower() == location.ToLower() &&
                    s.Type == "Workshift")
                .ToListAsync();
        }

        /// <summary>
        /// Checks if there is a schedule conflict for a user on a specific date and time range.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public async Task<bool> IsScheduleConflictAsync(int userId, DateOnly date, TimeOnly start, TimeOnly end)
        {
            return await _context.Schedules.AnyAsync(s =>
                (s.DonorId == userId || s.StaffId == userId) &&
                s.Date == date &&
                s.Status != "Cancelled" &&
                (
                    (start >= s.StartTime && start < s.EndTime) ||
                    (end > s.StartTime && end <= s.EndTime) ||
                    (start <= s.StartTime && end >= s.EndTime)
                ));
        }

        /// <summary>
        /// Adds a new schedule to the database.
        /// </summary>
        /// <param name="schedule"></param>
        /// <returns></returns>
        public async Task AddScheduleAsync(Schedule schedule)
        {
            await _context.Schedules.AddAsync(schedule);
        }

        /// <summary>
        /// Retrieves all schedules for a specific user by their ID, including related entities like Donor, Recipient, and Staff.
        /// </summary>
        /// <param name="donorId"></param>
        /// <returns></returns>
        public async Task<Schedule?> GetLastDonationByDonorIdAsync(int donorId)
        {
            return await _context.Schedules
                .Where(s => s.DonorId == donorId && s.Type == "Donation")
                .OrderByDescending(s => s.Date)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Saves all changes made in the context to the database.
        /// </summary>
        /// <returns></returns>
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<ScheduleDTO>> GetAllWorkshiftByUserIdAsync(int userId)
        {
            return await _context.Schedules
                .Where(s =>
                    s.StaffId == userId &&
                    s.Type == "Workshift")
                .Select(s => new ScheduleDTO
                {
                    ScheduleId = s.ScheduleId,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Type = s.Type,
                    Location = s.Location,
                    Status = s.Status,
                    StaffName = s.Staff != null ? s.Staff.FullName : null,
                    Notes = s.Notes
                })
                .ToListAsync();
        }

        public async Task<Schedule?> GetByIdAsync(int id) => await _context.Set<Schedule>().FindAsync(id);

        public async Task UpdateAsync(Schedule entity)
        {
            _context.Set<Schedule>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> WorkshiftExistsAsync(DateOnly date, TimeOnly start, string Location)
        {
            return await _context.Schedules.AnyAsync(s =>
            s.Date == date &&
            s.StartTime == start &&
            s.Location == Location &&
            s.Type == "Workshift");

        }
        public IQueryable<Schedule> GetQuery()
        {
            return _context.Schedules.AsQueryable();
        }
        public async Task<List<ScheduleDTO>> GetSchedulesByStatusAsync(string status)
        {
            return await _context.Schedules
                .Include(s => s.Donor)
                .Where(s => s.Status == status)
                .Select(s => new ScheduleDTO
                {
                    ScheduleId = s.ScheduleId,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Location = s.Location,
                    Status = s.Status,
                    DonorId = s.DonorId,
                    DonorName = s.Donor != null ? s.Donor.FullName : null,
                    BloodType = s.Donor != null ? s.Donor.Donor.BloodType : null, 
                    Notes = s.Notes,
                })
                .ToListAsync();
        }
        public async Task<List<Schedule>> GetWorkshiftsWithStaffByTimeAndLocationAsync(DateOnly date, TimeOnly startTime, TimeOnly endTime, string location)
        {
            return await _context.Schedules
                .Include(s => s.Staff)
                .ThenInclude(u => u.Staff) 
                .Where(s =>
                    s.Type == "Workshift" &&
                    s.Date == date &&
                    s.StartTime == startTime &&
                    s.EndTime == endTime &&
                    s.Location == location)
                .ToListAsync();
        }

        public async Task<Schedule?> GetUserScheduleByIdAsync(int scheduleId, int userId)
        {
            return await _context.Schedules
                .FirstOrDefaultAsync(s =>
                    s.ScheduleId == scheduleId &&
                    (s.DonorId == userId || s.RecipientId == userId));
        }

        public async Task<Schedule?> GetScheduleWithDonorAsync(int scheduleId)
        {
            return await _context.Schedules
                .Include(s => s.Donor)
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);
        }



    }
}
