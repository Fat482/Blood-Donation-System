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
                return "Đã phát hiện xung đột lịch trình. Vui lòng chọn thời gian khác.";
            }
            if (dto.Role == "Donor")
            {
                var lastDonation = await _scheduleRepository.GetLastDonationByDonorIdAsync(dto.UserId);
                if (lastDonation != null)
                {
                    var daysSinceLast = (dto.Date.ToDateTime(new TimeOnly(0, 0)) - lastDonation.Date.ToDateTime(new TimeOnly(0, 0))).TotalDays;
                    if (daysSinceLast < 84)
                    {
                        return $"Bạn phải đợi ít nhất 84 ngày giữa các lần hiến tặng. Lần hiến tặng cuối cùng là vào {lastDonation.Date}.";
                    }
                }
            }
            var availableStaff = await _scheduleRepository.GetWorkshiftsByTimeAndLocationAsync(dto.Date, dto.StartTime, dto.EndTime, dto.Location);
            var selectedStaff = availableStaff.FirstOrDefault();

            if (selectedStaff == null)
            {
                return "Không có nhân viên trực trong khoảng thời gian và địa điểm này.";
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

            return success ? "Lịch trình được tạo thành công." : "Lịch trình đăng kí thất bại";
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
