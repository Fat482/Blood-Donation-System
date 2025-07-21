using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IBloodUnitRepository
    {
        Task<BloodUnitDTO?> GetByIdAsync(int id);
        Task<List<BloodUnitDTO>> GetByBloodTypeAsync(string bloodType, string method);

        Task AddAsync(BloodUnit unit);
        Task<List<BloodUnit>> GetUnitsToExpireAsync(int expiryDays);
        Task<List<BloodInventory>> GetInventoryAsync();
        Task SaveChangesAsync();
        Task<int> GetAvailableBloodUnitCountAsync(string bloodType);
        Task MarkBloodUnitsAsUsedAsync(string bloodType, int quantity, int requestId);
        Task<List<BloodUnit>> GetCompatibleUnitsAsync(List<string> compatibleBloodTypes, string? componentType = null);
        Task<BloodUnit?> FindEntityByIdAsync(int id);
        Task<List<BloodUnit>> GetUnitsReservedForRequestAsync(int requestId);


    }
}
