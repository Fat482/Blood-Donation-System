using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonationService
    {
        Task<bool> ConfirmScheduleAsync(int scheduleId);
        Task<bool> RecordHealthScreeningAsync(HealthScreeningDTO dto);
        Task<bool> RecordDonationAsync(RecordDonationDTO dto);
    }
}
