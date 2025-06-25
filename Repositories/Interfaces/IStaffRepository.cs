using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IStaffRepository
    {
        Task<Staff?> GetByIdAsync(int userId); //lấy ra staff theo userId
    }
}
