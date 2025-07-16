using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IMemProfileService
    {
        Task<UserProfileDTO?> ViewOwnProfileAsync(int id);
        Task<bool> UpdateOwnProfileAsync(int idFromToken ,UpdateUserProfileDTO userProfile);
        Task<List<UserProfileDTO>> ViewAllUserProfile();
        Task<bool> DeleteUserProfileAsync(int id);
    }
}
