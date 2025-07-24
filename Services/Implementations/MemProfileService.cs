using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class MemProfileService : IMemProfileService
    {
        private readonly IUserRepository _userRepository;
        private readonly IDonorRepository _donorRepository;
        private readonly IGeocodingService _geocodingService;
        public MemProfileService(IUserRepository userRepository, IDonorRepository donorRepository, IGeocodingService geocodingService)
        {
            _userRepository = userRepository;
            _donorRepository = donorRepository;
            _geocodingService = geocodingService;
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
            if (!string.IsNullOrWhiteSpace(userProfile.FullName))
                user.FullName = userProfile.FullName;

            if (userProfile.DateOfBirth != null)
                user.DateOfBirth = userProfile.DateOfBirth.Value;

            if (!string.IsNullOrWhiteSpace(userProfile.Phone))
                user.Phone = userProfile.Phone;

            if (!string.IsNullOrWhiteSpace(userProfile.Address))
            {
                user.Address = userProfile.Address;

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(userProfile.Address);
                if (lat != null && lng != null)
                {
                    user.Latitude = (decimal)lat;
                    user.Longitude = (decimal)lng;
                }
            }

            if (!string.IsNullOrWhiteSpace(userProfile.Gender))
                user.Gender = userProfile.Gender;

            bool isDonor = user.UserRoles.Any(r => r.Role.Equals("Donor", StringComparison.OrdinalIgnoreCase));
            bool isRecipient = user.UserRoles.Any(r => r.Role.Equals("Recipient", StringComparison.OrdinalIgnoreCase));
          
            if (isDonor && !string.IsNullOrWhiteSpace(userProfile.BloodType))
            {
                user.Donor ??= new Donor { UserId = user.UserId };
                user.Donor.BloodType = userProfile.BloodType;
            }

            if (isRecipient)
            {
                if (!string.IsNullOrWhiteSpace(userProfile.BloodType))
                {
                    user.Recipient ??= new Recipient { UserId = user.UserId };
                    user.Recipient.BloodType = userProfile.BloodType;
                }
            }

            return await _userRepository.UpdateAsync(user);
        }

        public async Task<List<UserProfileDTO>> ViewAllUserProfile()
        {
            var users = await _userRepository.GetAllUsersWithDetailsAsync();
            return users.Select(u => new UserProfileDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                DateOfBirth = u.DateOfBirth,
                Email = u.Email,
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
            if(user == null) return null;
            var donationHistory = await _donorRepository.GetDonationHistory(user.UserId);
            return new UserProfileDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                DateOfBirth = user.DateOfBirth,
                BloodType = user.Donor?.BloodType ?? user.Recipient?.BloodType,
                Gender = user.Gender,
                Address = user.Address,
                Phone = user.Phone,
                DonationHistory = donationHistory,
                Position = user.Staff?.Position
            };
        }
    }
}
