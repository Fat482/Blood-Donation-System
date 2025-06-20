using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IScheduleRepository
    {
        Task<bool> IsScheduleConflictAsync(int userId, DateOnly date, TimeOnly startTime, TimeOnly endTime);
        Task AddScheduleAsync(Schedule schedule);
        Task<List<Staff>> GetAllStaffAsync();
        Task<bool> IsStaffBusyAsync(int staffId, DateOnly date, TimeOnly start, TimeOnly end);
        Task<List<ScheduleDTO>> GetAllSchedulesAsync();
        Task<bool> SaveChangesAsync();
    }
}
