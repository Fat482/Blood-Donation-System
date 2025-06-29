using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IBloodTransfusionService
    {
        Task<List<BloodTransfusionDTO>> GetAllBloodTransfusionsAsync();
        Task<BloodTransfusionDTO?> GetBloodTransfusionByIdAsync(int id);
    }
}
