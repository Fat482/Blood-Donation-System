using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IBloodUnitRepository
    {
        Task<BloodUnit?> GetByIdAsync(int id);
        Task<List<BloodUnit>> GetByBloodTypeAsync(string bloodType);

        Task AddAsync(BloodUnit unit);
        Task<List<BloodUnit>> GetUnitsToExpireAsync(int expiryDays);
        Task<List<BloodInventory>> GetInventoryAsync();
        Task SaveChangesAsync();
    }
}
