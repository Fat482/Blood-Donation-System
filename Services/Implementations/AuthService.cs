using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<AuthResultDTO>? ValidateUserAsync(LoginDTO dto)
        {
            var staff = await _userRepository.GetStaffByEmailAsync(dto.Email);
            if (staff != null && PasswordHelper.VerifyPassword(dto.Password, staff.Password))
            {
                return new AuthResultDTO
                {
                    IsValid = true,
                    Role = staff.Role ?? "Staff",
                    Id = staff.StaffId
                };
            }

            var donor = await _userRepository.GetDonorByEmailAsync(dto.Email);
            if (donor != null && PasswordHelper.VerifyPassword(dto.Password, donor.Password))
            {
                return new AuthResultDTO
                {
                    IsValid = true,
                    Role = "Donor",
                    Id = donor.DonorId
                };
            }


            var recipient = await _userRepository.GetRecipientByEmailAsync(dto.Email);
            if (recipient != null && PasswordHelper.VerifyPassword(dto.Password, recipient.Password))
            {
                return new AuthResultDTO
                {
                    IsValid = true,
                    Role = "Recipient",
                    Id = recipient.RecipientId
                };
            }

            return null;
        }
    }
}