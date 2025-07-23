using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IUserRepository
    {

        Task<Donor?> GetDonorByEmailAsync(string email);
        Task<User?> GetUserByEmailOrPhoneAsync(string email, string phone);
        Task<Recipient?> GetRecipientByEmailAsync(string email);
        Task<Staff?> GetStaffByEmailAsync(string email);
        Task<Staff> GetStaffByIdAsync(int userId);
        Task<List<Staff>> GetStaffsByIdsAsync(List<int> ids);
        Task AddUserAsync(User user);
        Task AddUserRoleAsync(UserRole userRole);
        Task AddRecipientAsync(Recipient recipient);
        Task AddDonorAsync(Donor donor);
        Task AddStaffAsync(Staff staff);
        Task<User?> GetByIdWithDetailsAsync(int userId);
        Task<List<User>> GetAllUsersWithDetailsAsync();
        Task<bool> UpdateAsync(User user);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> SaveChangesAsync();

    }
}
