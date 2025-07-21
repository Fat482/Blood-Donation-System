using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IStaffRepository
    {
        Task<List<User>> GetAllStaffAsync();
        Task<User?> GetStaffByIdAsync(int id);
        Task<List<User>> SearchStaffByEmailKeywordAsync(string keyword);
        Task<List<User>> SearchStaffByFullNameKeywordAsync(string keyword);
        Task<bool> UpdateStaffAsync(User user);
        Task<bool> DeleteStaffAsync(int id);
    }
}
