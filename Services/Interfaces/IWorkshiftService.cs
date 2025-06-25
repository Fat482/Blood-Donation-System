using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IWorkshiftService
    {
        Task<bool> AssignWorkshiftAsync(AssignWorkshiftDTO dto);
        Task<List<ScheduleDTO>> GetWorkshiftsAsync(DateOnly date, string? location = null);
    }


}
