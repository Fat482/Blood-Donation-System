using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IScheduleRepository
    {
        Task<bool> IsScheduleConflictAsync(int userId, DateOnly date, TimeOnly startTime, TimeOnly endTime);
        Task AddScheduleAsync(Schedule schedule);
        Task<bool> SaveChangesAsync();
    }
}
