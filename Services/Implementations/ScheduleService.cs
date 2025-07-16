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
            // ✅ Chuyển Shift → StartTime, EndTime
            var (startTime, endTime) = dto.Shift.ToLower() switch
            {
                "morning" => (new TimeOnly(6, 0), new TimeOnly(14, 0)),
                "afternoon" => (new TimeOnly(14, 0), new TimeOnly(22, 0)),
                "night" => (new TimeOnly(22, 0), new TimeOnly(6, 0)), // lưu ý: qua ngày
                _ => throw new ArgumentException("Ca không hợp lệ. Chỉ chấp nhận Morning, Afternoon, Night.")
            };

            // Check conflict lịch trùng
            bool hasConflict = await _scheduleRepository
                .IsScheduleConflictAsync(dto.UserId, dto.Date, startTime, endTime);

            if (hasConflict)
            {
                return "Đã phát hiện xung đột lịch trình. Vui lòng chọn thời gian khác.";
            }

            // Check donor có đủ 84 ngày chưa
            if (dto.Role == "Donor")
            {
                var lastDonation = await _scheduleRepository.GetLastDonationByDonorIdAsync(dto.UserId);
                if (lastDonation != null)
                {
                    var daysSinceLast = (dto.Date.ToDateTime(new TimeOnly(0, 0)) - lastDonation.Date.ToDateTime(new TimeOnly(0, 0))).TotalDays;
                    if (daysSinceLast < 84)
                    {
                        return $"Bạn phải đợi ít nhất 84 ngày giữa các lần hiến. Lần gần nhất: {lastDonation.Date:dd/MM/yyyy}.";
                    }
                }
            }

            // Tìm staff đang trực đúng thời điểm và địa điểm
            var availableStaff = await _scheduleRepository.GetWorkshiftsByTimeAndLocationAsync(dto.Date, startTime, endTime, dto.Location);
            var selectedStaff = availableStaff.FirstOrDefault();

            if (selectedStaff == null)
            {
                return "Không có nhân viên trực trong khoảng thời gian và địa điểm này.";
            }

            // Tạo lịch trình mới
            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = startTime,
                EndTime = endTime,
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

            return success ? "Lịch trình được tạo thành công." : "Lịch trình đăng ký thất bại.";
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

        public async Task CreateWorkshiftAsync(CreateWorkshiftDTO dto)
        {
            var (startTime, endTime) = GetShiftTimes(dto.Shift);

            
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (dto.Date < today)
                throw new InvalidOperationException("Không thể tạo ca làm việc cho ngày trong quá khứ.");

            bool exists = await _scheduleRepository.WorkshiftExistsAsync(dto.Date, startTime, dto.Location);
            if (exists)
                throw new Exception("Ca làm việc đã tồn tại tại thời điểm và địa điểm này.");

            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = startTime,
                EndTime = endTime,
                Type = "Workshift",
                Location = dto.Location,
                Status = "Scheduled",
                Notes = dto.Notes,
                StaffId = null
            };

            await _scheduleRepository.AddScheduleAsync(schedule);
            await _scheduleRepository.SaveChangesAsync();
        }

        private (TimeOnly Start, TimeOnly End) GetShiftTimes(string shift)
        {
            return shift.ToLower() switch
            {
                "morning" => (new TimeOnly(6, 0), new TimeOnly(14, 0)),
                "afternoon" => (new TimeOnly(14, 0), new TimeOnly(22, 0)),
                "night" => (new TimeOnly(22, 0), new TimeOnly(6, 0)), 
                _ => throw new ArgumentException("Ca làm việc không hợp lệ. Chỉ nhận: Morning, Afternoon, Night.")
            };
        }

        public Task<List<ScheduleDTO>> GetSchedulesByStatusAsync(string status)
        {
            return _scheduleRepository.GetSchedulesByStatusAsync(status);
        }



    }
}
