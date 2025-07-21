using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IBloodInventoryService
    {
        Task<List<BloodInventory>> GetInventoryAsync();
        Task<BloodUnitDTO?> GetByIdAsync(int id);
        Task<List<BloodUnitDTO>> GetByBloodTypeAsync(string bloodType, string method);
        Task AddUnitAsync(BloodUnitCreateDTO dto);
        Task UpdateStatusAsync(int id, string status);
        Task AutoExpireUnitsAsync();
    }
}
