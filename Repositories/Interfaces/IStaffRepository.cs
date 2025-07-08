using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IStaffRepository
    {
        Task<List<StaffDTO>> GetAllStaffAsync();
    }
}
