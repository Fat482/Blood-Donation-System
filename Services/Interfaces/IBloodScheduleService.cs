using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IBloodScheduleService
    {
        Task<string> RegisterScheduleAsync(BloodScheduleRegistrationDTO bloodScheduleRegistrationDTO );
    }
}
