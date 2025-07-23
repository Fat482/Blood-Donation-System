using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IWorkshiftService
    {
        Task<bool> AssignWorkshiftAsync(AssignWorkshiftDTO dto);
        Task<List<ScheduleDTO>> GetWorkshiftsAsync(DateOnly date);
        Task<List<ScheduleDTO>> GetWorkshiftByWeekAsync(DateOnly referenceDate);
        Task<List<ScheduleDTO>> GetAllWorkshiftByUserId(int userId);
        Task<WorkshiftDetailDTO?> GetWorkshiftDetailAsync(DateOnly date, string shift, string location);
    }
}
