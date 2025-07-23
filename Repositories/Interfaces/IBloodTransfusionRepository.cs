using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IBloodTransfusionRepository
    {
        Task AddBloodTransfusionAsync(BloodTransfusion transfusion);
        Task<List<BloodTransfusion>> GetAllAsync();
        Task<BloodTransfusion?> GetByIdAsync(int id);
    }
}
