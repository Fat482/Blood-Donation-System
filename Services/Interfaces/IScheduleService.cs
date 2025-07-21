using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<string> RegisterScheduleAsync(ScheduleRegistrationDTO scheduleRegistrationDTO, int userId);
        Task<List<ScheduleDTO>> GetAllSchedulesAsync();
        Task<List<ScheduleDTO>> GetSchedulesByWeekAsync(DateOnly referenceDate);
        Task<List<ScheduleDTO>> GetSchedulesByMonthAsync(int year, int month);
        Task<List<ScheduleDTO>> GetAllScheduleByUserIdAsync(int userId);
        Task CreateWorkshiftAsync(CreateWorkshiftDTO createWorkshiftDTO);
        Task<List<ScheduleDTO>> GetSchedulesByStatusAsync(string status);
        Task<IEnumerable<ScheduleDTO>> GetWorkshiftsByDateAndLocationAsync(DateOnly date, string? location = null);
        Task<string> CancelUserScheduleAsync(int scheduleId, int userId);
    }
}
