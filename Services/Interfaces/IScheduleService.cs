using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<string> RegisterScheduleAsync(ScheduleRegistrationDTO scheduleRegistrationDTO );

        Task<List<ScheduleDTO>> GetAllSchedulesAsync();

        Task<List<ScheduleDTO>> GetAllScheduleByUserIdAsync(int userId);

    }
}
