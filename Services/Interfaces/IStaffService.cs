using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IStaffService
    {
        Task<bool> RegisterStaffAsync(StaffRegisterDTO dto);
    }
}
