using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<string> RegisterScheduleAsync(BloodScheduleRegistrationDTO bloodScheduleRegistrationDTO );

        Task<List<ScheduleDTO>> GetAllSchedulesAsync();

    }
}
