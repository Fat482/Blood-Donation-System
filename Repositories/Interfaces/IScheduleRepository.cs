using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IScheduleRepository
    {
        Task<List<ScheduleDTO>> GetAllSchedulesAsync();
        Task<bool> IsScheduleConflictAsync(int userId, DateOnly date, TimeOnly start, TimeOnly end);
        Task<bool> WorkshiftExistsAsync(DateOnly date, TimeOnly start, string Location);
        Task AddScheduleAsync(Schedule schedule);
        Task<List<Schedule>> GetWorkshiftsByTimeAndLocationAsync(DateOnly date, TimeOnly start, TimeOnly end, string location);
        Task<Schedule?> GetLastDonationByDonorIdAsync(int donorId);
        Task<List<ScheduleDTO>> GetAllWorkshiftByUserIdAsync(int userId);
        Task<bool> SaveChangesAsync();
        Task<Schedule?> GetByIdAsync(int id);
        Task UpdateAsync(Schedule entity);
        IQueryable<Schedule> GetQuery();
        Task<List<ScheduleDTO>> GetSchedulesByStatusAsync(string status);
        Task<List<Schedule>> GetWorkshiftsWithStaffByTimeAndLocationAsync(DateOnly date, TimeOnly startTime, TimeOnly endTime, string location);
        Task<Schedule?> GetUserScheduleByIdAsync(int scheduleId, int userId);
        Task<Schedule?> GetScheduleWithDonorAsync(int scheduleId);

    }
}
