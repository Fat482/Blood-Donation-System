using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class WorkshiftService : IWorkshiftService
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IUserRepository _userRepository;

        public WorkshiftService(IUserRepository userRepository, IScheduleRepository scheduleRepository)
        {
            _userRepository = userRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task<bool> AssignWorkshiftAsync(AssignWorkshiftDTO dto)
        {
            var staff = await _userRepository.GetStaffByIdAsync(dto.StaffId);
            if (staff == null || (staff.Position != "Doctor" && staff.Position != "Nurse"))
                throw new ArgumentException("Nhân viên phải là Bác sĩ hoặc Y tá.");

            // Xác định thời gian bắt đầu và kết thúc theo ca
            var (startTime, endTime) = dto.Shift.ToLower() switch
            {
                "morning" => (new TimeOnly(6, 0), new TimeOnly(14, 0)),
                "afternoon" => (new TimeOnly(14, 0), new TimeOnly(22, 0)),
                "night" => (new TimeOnly(22, 0), new TimeOnly(6, 0)),
                _ => throw new ArgumentException("Ca không hợp lệ. Chỉ chấp nhận Morning, Afternoon, Night.")
            };

            // Lấy tất cả workshift của ca này (theo Date + Time + Location)
            var workshiftSchedules = await _scheduleRepository
                .GetWorkshiftsWithStaffByTimeAndLocationAsync(dto.Date, startTime, endTime, dto.Location);

            // Đếm số bác sĩ và y tá đã có trong ca này
            int doctorCount = workshiftSchedules.Count(s => s.Staff?.Staff?.Position == "Doctor");
            int nurseCount = workshiftSchedules.Count(s => s.Staff?.Staff?.Position == "Nurse");

            // Check giới hạn
            if (staff.Position == "Doctor" && doctorCount >= 1)
                throw new InvalidOperationException("Mỗi ca chỉ được phép có một bác sĩ.");

            if (staff.Position == "Nurse" && nurseCount >= 2)
                throw new InvalidOperationException("Chỉ tối đa hai y tá được phân vào mỗi ca.");

            // Tìm dòng Schedule trống (StaffId == null) trong ca
            var emptySlot = workshiftSchedules.FirstOrDefault(s => s.StaffId == null);
            if (emptySlot != null)
            {
                emptySlot.StaffId = dto.StaffId;
            }
            else
            {
                // Nếu chưa đủ 3 dòng, thêm dòng mới
                if (workshiftSchedules.Count >= 3)
                    throw new InvalidOperationException("Ca này đã đủ số lượng nhân viên.");

                var newSchedule = new Schedule
                {
                    Date = dto.Date,
                    StartTime = startTime,
                    EndTime = endTime,
                    Location = dto.Location,
                    StaffId = dto.StaffId,
                    Type = "Workshift",
                    Status = "Scheduled",
                    Notes = null
                };

                await _scheduleRepository.AddScheduleAsync(newSchedule);
            }

            return await _scheduleRepository.SaveChangesAsync();
        }



        public async Task<List<ScheduleDTO>> GetWorkshiftByWeekAsync(DateOnly referenceDate)
        {
            var allSchedules = await _scheduleRepository.GetAllSchedulesAsync();

            // Tính thứ trong tuần (Monday = 1, Sunday = 7)
            int dayOfWeek = (int)referenceDate.DayOfWeek;
            dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek;

            // Tính ngày đầu tuần và cuối tuần
            var startOfWeek = referenceDate.AddDays(-(dayOfWeek - 1));
            var endOfWeek = referenceDate.AddDays(7 - dayOfWeek);

            // Lọc các lịch là Workshift trong tuần
            var workshifts = allSchedules
                .Where(s =>
                    s.Type == "Workshift" &&
                    s.Date >= startOfWeek &&
                    s.Date <= endOfWeek)
                .ToList();

            return workshifts;
        }


        public async Task<List<ScheduleDTO>> GetWorkshiftsAsync(DateOnly date)
        {
            var workshifts = await _scheduleRepository.GetAllSchedulesAsync();
            var filtered = workshifts
                .Where(w => w.Type == "Workshift" && w.Date == date);
            return filtered.ToList();
        }



        public async Task<List<ScheduleDTO>> GetAllWorkshiftByUserId(int userId)
        {
            var allworkshifts = await _scheduleRepository.GetAllWorkshiftByUserIdAsync(userId);

            //var filtered = allworkshifts
            //    .Where(s => s.StaffId == userId)
            //    .ToList();
            return allworkshifts;
        }

        public async Task<WorkshiftDetailDTO?> GetWorkshiftDetailAsync(DateOnly date, string shift, string location)
        {
            var (startTime, endTime) = shift.ToLower() switch
            {
                "morning" => (new TimeOnly(6, 0), new TimeOnly(14, 0)),
                "afternoon" => (new TimeOnly(14, 0), new TimeOnly(22, 0)),
                "night" => (new TimeOnly(22, 0), new TimeOnly(6, 0)),
                _ => throw new ArgumentException("Ca không hợp lệ. Chỉ chấp nhận Morning, Afternoon, Night.")
            };

            var schedules = await _scheduleRepository.GetWorkshiftsWithStaffByTimeAndLocationAsync(date, startTime, endTime, location);
            if (!schedules.Any()) return null;

            var result = new WorkshiftDetailDTO
            {
                Date = date,
                Shift = shift,
                Location = location
            };

            foreach (var s in schedules)
            {
                if (s.Staff == null || s.Staff.Staff == null) continue;

                var staffDto = new StaffDTO
                {
                    UserId = s.Staff.UserId,
                    FullName = s.Staff.FullName,
                    Email = s.Staff.Email,
                    Phone = s.Staff.Phone ?? "",
                    IsActive = s.Staff.IsActive,
                    Position = s.Staff.Staff?.Position ?? "Unknown"
                };


                if (staffDto.Position == "Doctor")
                    result.Doctor = staffDto;
                else if (staffDto.Position == "Nurse")
                    result.Nurses.Add(staffDto);
            }

            return result;
        }



    }
}
