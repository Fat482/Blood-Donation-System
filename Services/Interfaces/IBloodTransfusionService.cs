using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IBloodTransfusionService
    {
        Task<List<BloodTransfusionDTO>> GetAllBloodTransfusionsAsync();
        Task<BloodTransfusionDTO?> GetBloodTransfusionByIdAsync(int id);
    }
}
