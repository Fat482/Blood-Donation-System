using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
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

            // Xác định giờ bắt đầu/kết thúc theo shift
            var (startTime, endTime) = dto.Shift.ToLower() switch
            {
                "morning" => (new TimeOnly(6, 0), new TimeOnly(14, 0)),
                "afternoon" => (new TimeOnly(14, 0), new TimeOnly(22, 0)),
                "night" => (new TimeOnly(22, 0), new TimeOnly(6, 0)),
                _ => throw new ArgumentException("Ca không hợp lệ. Chỉ chấp nhận Morning, Afternoon, Night.")
            };

            // Lấy danh sách workshift trùng thời gian và địa điểm
            var existingWorkshifts = await _scheduleRepository
                .GetWorkshiftsByTimeAndLocationAsync(dto.Date, startTime, endTime, dto.Location);

            // Đếm số bác sĩ và y tá đã có trong ca này
            var staffIdsInShift = existingWorkshifts
                .Where(s => s.StaffId != null)
                .Select(s => s.StaffId!.Value)
                .ToList();

            var staffList = await _userRepository.GetStaffsByIdsAsync(staffIdsInShift);

            int doctorCount = staffList.Count(s => s.Position == "Doctor");
            int nurseCount = staffList.Count(s => s.Position == "Nurse");

            if (staff.Position == "Doctor" && doctorCount >= 1)
                throw new InvalidOperationException("Mỗi ca chỉ được phép có một bác sĩ.");

            if (staff.Position == "Nurse" && nurseCount >= 2)
                throw new InvalidOperationException("Chỉ tối đa hai y tá được phân vào mỗi ca.");

            // Gán nhân viên vào 1 ca trống (đã tồn tại nhưng chưa có StaffId)
            var emptyShift = existingWorkshifts.FirstOrDefault(s => s.StaffId == null);
            if (emptyShift == null)
                throw new InvalidOperationException("Không còn ca trống để gán nhân viên vào.");

            emptyShift.StaffId = dto.StaffId;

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


    }
}
