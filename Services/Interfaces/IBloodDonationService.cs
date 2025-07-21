using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IBloodDonationService
    {
        Task<int> CreateBloodRequestAsync(BloodRequestDTO dto);
        Task<int> ScheduleDonationAsync(ScheduleDonationDTO dto);
        Task<int> RecordDonationAsync(RecordDonationDTO dto);
    }
}