using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonorService
    {
        //Task<DonorListDTO?> GetDonorByIdAsync(int donorId);
        Task<bool> RegisterDonorAsync(DonorRegisterDTO dto);
    }
}
