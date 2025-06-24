using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IUserRepository
    {

        Task<Donor?> GetDonorByEmailAsync(string email);
        Task<Recipient?> GetRecipientByEmailAsync(string email);
        Task<Staff?> GetStaffByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task AddUserRoleAsync(UserRole userRole);
        Task AddRecipientAsync(Recipient recipient);
        Task AddDonorAsync(Donor donor);
        Task AddStaffAsync(Staff staff);
        Task<bool> SaveChangesAsync();
    }
}
