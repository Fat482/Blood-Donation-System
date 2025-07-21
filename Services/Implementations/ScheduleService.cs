using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IConfiguration _configuration;

        public ScheduleService(IScheduleRepository scheduleRepository, IConfiguration configuration)
        {
            _scheduleRepository = scheduleRepository;
            _configuration = configuration;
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



        public async Task<string> RegisterScheduleAsync(ScheduleRegistrationDTO dto, int userId)
        {
            var (startTime, endTime) = dto.Shift.ToLower() switch
            {
                "morning" => (new TimeOnly(8, 0), new TimeOnly(11, 0)),
                "afternoon" => (new TimeOnly(16, 0), new TimeOnly(19, 0)),
                _ => throw new ArgumentException("Ca không hợp lệ. Chỉ chấp nhận buổi sáng và buổi chiều")
            };

            bool hasConflict = await _scheduleRepository
                .IsScheduleConflictAsync(userId, dto.Date, startTime, endTime);

            if (hasConflict)
            {
                return "Đã phát hiện xung đột lịch trình. Vui lòng chọn thời gian khác.";
            }

            int minDays = int.TryParse(_configuration["BloodDonationRules:MinDaysBetweenDonations"], out var parsed) ? parsed : 84;

            if (dto.Role.Equals("Donor", StringComparison.OrdinalIgnoreCase))
            {
                var lastDonation = await _scheduleRepository.GetLastDonationByDonorIdAsync(userId);
                if (lastDonation != null)
                {
                    var daysSinceLast = (dto.Date.ToDateTime(new TimeOnly(0, 0)) -
                                         lastDonation.Date.ToDateTime(new TimeOnly(0, 0))).TotalDays;

                    if (daysSinceLast < minDays)
                    {
                        return $"Bạn phải đợi ít nhất {minDays} ngày giữa các lần hiến. Lần gần nhất: {lastDonation.Date:dd/MM/yyyy}.";
                    }
                }
            }

            var availableStaff = await _scheduleRepository
                .GetWorkshiftsByTimeAndLocationAsync(dto.Date, startTime, endTime, dto.Location);

            var selectedStaff = availableStaff.FirstOrDefault();

            if (selectedStaff == null)
            {
                return "Không có nhân viên trực trong khoảng thời gian và địa điểm này.";
            }

            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = startTime,
                EndTime = endTime,
                Location = dto.Location,
                StaffId = selectedStaff.StaffId,
                Type = dto.Role.Equals("Donor", StringComparison.OrdinalIgnoreCase) ? "Donation" : "Transfusion",
                DonorId = dto.Role.Equals("Donor", StringComparison.OrdinalIgnoreCase) ? userId : null,
                RecipientId = dto.Role.Equals("Recipient", StringComparison.OrdinalIgnoreCase) ? userId : null,
                Status = "Pending", 
                Notes = dto.Notes
            };

            await _scheduleRepository.AddScheduleAsync(schedule);
            bool success = await _scheduleRepository.SaveChangesAsync();

            return success
                ? "Lịch trình được tạo thành công."
                : "Lịch trình đăng ký thất bại.";
        }




        public async Task<List<ScheduleDTO>> GetSchedulesByWeekAsync(DateOnly referenceDate)
        {
            // Lấy tất cả lịch
            var allSchedules = await _scheduleRepository.GetAllSchedulesAsync();

            // Tìm thứ mấy trong tuần (Monday = 1, Sunday = 7)
            int dayOfWeek = (int)referenceDate.DayOfWeek;
            dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek; // Nếu là Chủ nhật thì thành 7

            var startOfWeek = referenceDate.AddDays(-(dayOfWeek - 1));
            var endOfWeek = referenceDate.AddDays(7 - dayOfWeek);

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

        public async Task<IEnumerable<ScheduleDTO>> GetWorkshiftsByDateAndLocationAsync(DateOnly date, string? location = null)
        {
            var schedules = await _scheduleRepository.GetAllSchedulesAsync();

            var filtered = schedules
                .Where(w => w.Type == "Workshift" && w.Date == date);

            if (!string.IsNullOrEmpty(location))
                filtered = filtered.Where(w => w.Location == location);

            return filtered;
        }

        public async Task<string> CancelUserScheduleAsync(int scheduleId, int userId)
        {
            var schedule = await _scheduleRepository.GetUserScheduleByIdAsync(scheduleId, userId);
            if (schedule == null)
                return "Không tìm thấy lịch phù hợp để hủy.";

            if (schedule.Status != "Pending")
                return "Không thể hủy lịch đã được xác nhận hoặc đã hoàn thành.";

            schedule.Status = "Canceled";

            var success = await _scheduleRepository.SaveChangesAsync();
            return success ? "Hủy lịch thành công." : "Hủy lịch thất bại.";
        }

    }
}
