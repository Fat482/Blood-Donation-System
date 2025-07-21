using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IRecipientRepository
    {
        //Task<User> GetUserByEmailAsync(string email);
        //Task AddUserAsync(User user);
        //Task AddUserRoleAsync(UserRole userRole);
        //Task AddRecipientAsync(Recipient recipient);
        //Task<bool> SaveChangesAsync();
        Task<List<User>> GetAllRecipientsAsync();
        Task<Recipient?> GetRecipientByUserIdAsync(int id);
        Task<List<Recipient>> GetRecipientAsyncByKeyword(string keyword);
        Task<List<User>> GetAllRecipientsIsActiveAsync();
    }
}
