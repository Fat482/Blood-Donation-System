using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<string?> GetUserRoleNameAsync(int userId);
        Task<bool> SaveChangesAsync();
    }
}
