using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public Task<List<ScheduleDTO>> GetAllSchedulesAsync()
        {
            return _scheduleRepository.GetAllSchedulesAsync();
        }

        public async Task<List<ScheduleDTO>> GetAllScheduleByUserIdAsync(int userId)
        {
            var allSchedules = await _scheduleRepository.GetAllSchedulesAsync();

            var filtered = allSchedules
                .Where(s =>
                    s.StaffId == userId ||
                    s.DonorId == userId ||
                    s.RecipientId == userId)
                .ToList();

            return filtered;
        }


        public async Task<string> RegisterScheduleAsync(ScheduleRegistrationDTO dto)
        {
            bool hasConflict = await _scheduleRepository.IsScheduleConflictAsync(dto.UserId, dto.Date, dto.StartTime, dto.EndTime);

            if (hasConflict)
            {
                return "Schedule conflict detected. Please choose a different time.";
            }
            if (dto.Role == "Donor")
            {
                var lastDonation = await _scheduleRepository.GetLastDonationByDonorIdAsync(dto.UserId);
                if (lastDonation != null)
                {
                    var daysSinceLast = (dto.Date.ToDateTime(new TimeOnly(0, 0)) - lastDonation.Date.ToDateTime(new TimeOnly(0, 0))).TotalDays;
                    if (daysSinceLast < 84)
                    {
                        return $"You must wait at least 84 days between donations. Last donation was on {lastDonation.Date}.";
                    }
                }
            }
            var availableStaff = await _scheduleRepository.GetWorkshiftsByTimeAndLocationAsync(dto.Date, dto.StartTime, dto.EndTime, dto.Location);
            var selectedStaff = availableStaff.FirstOrDefault();

            if (selectedStaff == null)
            {
                return "No staff is on duty for this timeslot and location.";
            }

            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Location = dto.Location,
                StaffId = selectedStaff.StaffId,
                Type = dto.Role == "Donor" ? "Donation" : "Transfusion",
                DonorId = dto.Role == "Donor" ? dto.UserId : null,
                RecipientId = dto.Role == "Recipient" ? dto.UserId : null,
                Status = "Scheduled",
                Notes = dto.Notes
            };

            await _scheduleRepository.AddScheduleAsync(schedule);
            bool success = await _scheduleRepository.SaveChangesAsync();

            return success ? "Schedule successfully created." : "Failed to save schedule.";
        }

        public async Task<List<ScheduleDTO>> GetSchedulesByWeekAsync(DateOnly referenceDate)
        {
            // Lấy tất cả lịch
            var allSchedules = await _scheduleRepository.GetAllSchedulesAsync();

            // Tìm thứ mấy trong tuần (Monday = 1, Sunday = 7)
            int dayOfWeek = (int)referenceDate.DayOfWeek;
            dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek; // Nếu là Chủ nhật thì thành 7

            // Tính ngày bắt đầu (thứ 2) và ngày kết thúc (chủ nhật) của tuần đó
            var startOfWeek = referenceDate.AddDays(-(dayOfWeek - 1));
            var endOfWeek = referenceDate.AddDays(7 - dayOfWeek);

            // Lọc lịch nằm trong tuần
            return allSchedules
                .Where(s => s.Date >= startOfWeek && s.Date <= endOfWeek)
                .ToList();
        }

        public async Task<List<ScheduleDTO>> GetSchedulesByMonthAsync(int year, int month)
        {
            // Lấy tất cả lịch
            var allSchedules = await _scheduleRepository.GetAllSchedulesAsync();

            var startOfMonth = new DateOnly(year, month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // Lọc lịch nằm trong tháng
            return allSchedules
                .Where(s => s.Date >= startOfMonth && s.Date <= endOfMonth)
                .ToList();
        }
    }
}
