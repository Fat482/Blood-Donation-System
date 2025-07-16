using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<bool> ToggleUserActiveStatusAsync(int userId, bool isActive);
    }
}
