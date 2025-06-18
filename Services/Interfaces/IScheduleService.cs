using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<string> RegisterScheduleAsync(BloodScheduleRegistrationDTO bloodScheduleRegistrationDTO );
    }
}
