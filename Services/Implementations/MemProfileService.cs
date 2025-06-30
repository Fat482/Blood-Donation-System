using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
    public class MemProfileService : IMemProfileService
    {
        private readonly IUserRepository _userRepository;
        public MemProfileService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> DeleteUserProfileAsync(int id)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(id);
            if (user == null) return false;
            await _userRepository.DeleteUserAsync(id);
            return true;
            
        }

        public async Task<bool> UpdateOwnProfileAsync(int idFromToken, UpdateUserProfileDTO userProfile)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(idFromToken);
            if (user == null) return false;
            user.FullName = userProfile.FullName;
            user.DateOfBirth = userProfile.DateOfBirth;
            user.Phone = userProfile.Phone;
            user.Address = userProfile.Address;
            user.Gender = userProfile.Gender;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<List<UserProfileDTO>> ViewAllUserProfile()
        {
            var users = await _userRepository.GetAllUsersWithDetailsAsync();
            return users.Select(u => new UserProfileDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                DateOfBirth = u.DateOfBirth,
                Phone = u.Phone,
                Address = u.Address,
                Gender = u.Gender,
                BloodType = u.Donor?.BloodType ?? u.Recipient?.BloodType,
                LastDonationDate = u.Donor?.LastDonationDate,
                Position = u.Staff?.Position
            }).ToList();
        }

        public async Task<UserProfileDTO?> ViewOwnProfileAsync(int id)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(id);
            if (user == null) return null;
            return new UserProfileDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                DateOfBirth = user.DateOfBirth,
                BloodType = user.Donor?.BloodType ?? user.Recipient?.BloodType,
                Gender = user.Gender,
                Address = user.Address,
                Phone = user.Phone,
                LastDonationDate = user.Donor?.LastDonationDate,
                Position = user.Staff?.Position
            };
        }
    }
}
