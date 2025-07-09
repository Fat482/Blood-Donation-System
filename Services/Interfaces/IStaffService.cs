using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IStaffService
    {
        Task<bool> RegisterStaffAsync(StaffRegisterDTO dto);

        Task<List<StaffDTO>> GetAllStaffAsync();
    }
}
