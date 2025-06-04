using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    //public interface IRecipientRepository
    //{
    //    Task<Recipient?> GetRecipientByIdAsync(int id); 
    //    Task<Recipient?> GetRecipientByEmailAsync(string email); 
    //    Task AddAsync(Recipient recipient); // Add a new recipient

    //    //Task UpdateAsync(Recipient recipient); // Update an existing recipient
    //    //Task DeleteAsync(int id); // Delete a recipient by ID
    //    Task<bool> SaveChangesAsync(); 

    //}

    public interface IRecipientRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task AddUserRoleAsync(UserRole userRole);
        Task AddRecipientAsync(Recipient recipient);
        Task<bool> SaveChangesAsync();
    }
}
