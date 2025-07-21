using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<bool> ToggleUserActiveStatusAsync(int userId, bool isActive);
    }
}
