using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IBloodInventoryService
    {
        Task<List<BloodInventory>> GetInventoryAsync();
        Task<BloodUnit?> GetByIdAsync(int id);
        Task<List<BloodUnit>> GetByBloodTypeAsync(string bloodType);
        Task AddUnitAsync(BloodUnitCreateDTO dto);
        Task UpdateStatusAsync(int id, string status);
        Task AutoExpireUnitsAsync();
    }
}
