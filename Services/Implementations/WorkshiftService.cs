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

            var existingWorkshifts = await _scheduleRepository.GetWorkshiftsByTimeAndLocationAsync(dto.Date, dto.StartTime, dto.EndTime, dto.Location);

            var staffIdsInShift = existingWorkshifts.Select(s => s.StaffId).ToList();

            var staffList = await _userRepository.GetStaffsByIdsAsync(staffIdsInShift);

            int doctorCount = staffList.Count(s => s.Position == "Doctor");
            int nurseCount = staffList.Count(s => s.Position == "Nurse");

            if (staff.Position == "Doctor" && doctorCount >= 1)
                throw new InvalidOperationException("Mỗi ca chỉ được phép có một bác sĩ vào phòng này.");
            if (staff.Position == "Nurse" && nurseCount >= 2)
                throw new InvalidOperationException("Chỉ có hai y tá được phép vào phòng này mỗi ca.");

            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Type = "Workshift",
                StaffId = dto.StaffId,
                Location = dto.Location,
                Status = "Scheduled"
            };
            await _scheduleRepository.AddScheduleAsync(schedule);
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
