using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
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
        Task<List<BloodUnit>> GetUnitsReservedForRequestAsync(int requestId);


    }
}
