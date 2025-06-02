using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonorService
    {
        Task<bool> RegisterDonorAsync(DonorRegisterDTO dto);
    }
}
