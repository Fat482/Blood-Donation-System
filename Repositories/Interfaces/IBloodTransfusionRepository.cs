using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IBloodTransfusionRepository
    {
        Task AddBloodTransfusionAsync(BloodTransfusion transfusion);
        Task<List<BloodTransfusion>> GetAllAsync();
        Task<BloodTransfusion?> GetByIdAsync(int id);
    }
}
