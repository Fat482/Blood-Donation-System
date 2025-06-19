using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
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
