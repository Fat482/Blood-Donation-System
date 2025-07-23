using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IStaffService
    {
        Task<bool> RegisterStaffAsync(StaffRegisterDTO dto);

        //phat
        Task<List<StaffDTO>> GetAllStaffAsync();
        Task<StaffDTO?> GetStaffByIdAsync(int id);
        Task<List<StaffDTO>> SearchStaffByEmailAsync(string keyword);
        Task<List<StaffDTO>> SearchStaffByFullNameAsync(string keyword);
        Task<bool> UpdateStaffAsync(StaffDTO dto);
        Task<bool> DeleteStaffAsync(int id);
    }
}
