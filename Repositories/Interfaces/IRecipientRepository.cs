using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IRecipientRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task AddUserRoleAsync(UserRole userRole);
        Task AddRecipientAsync(Recipient recipient);
        Task<bool> SaveChangesAsync();
        Task<Recipient?> GetRecipientByUserIdAsync(int id);
    }
}
