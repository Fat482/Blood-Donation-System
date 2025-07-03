using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonorService
    {
        Task<bool> RegisterDonorAsync(DonorRegisterDTO dto);
        
    }
}
