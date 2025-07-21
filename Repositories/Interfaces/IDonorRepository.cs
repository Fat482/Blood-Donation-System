using BloodDonationSupportSystem.Models.Entities;
using System.Threading.Tasks;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IDonorRepository
    {
        //Task<User?> GetUserByEmailAsync(string email);
        //Task AddUserAsync(User user);
        //Task AddUserRoleAsync(UserRole userRole);
        //Task AddDonorAsync(Donor donor);
        //Task<bool> SaveChangesAsync();
        Task<List<DateOnly>?> GetDonationHistory(int id);
    }
}
