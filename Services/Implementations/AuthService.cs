using DuyBranch.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    //public class AuthService : IAuthService
    //{
    //    private readonly IUserRepository _userRepository;
    //    public AuthService(IUserRepository userRepository)
    //    {
    //        _userRepository = userRepository;
    //    }
    //    public async Task<AuthResultDTO>? ValidateUserAsync(LoginDTO dto)
    //    {
    //        var staff = await _userRepository.GetStaffByEmailAsync(dto.Email);
    //        if (staff != null && dto.Password.Equals(staff.Password))
    //        {
    //            return new AuthResultDTO
    //            {
    //                IsValid = true,
    //                Role = staff.Role ?? "Staff",
    //                Id = staff.StaffId
    //            };
    //        }

    //        var donor = await _userRepository.GetDonorByEmailAsync(dto.Email);
    //        if (donor != null && PasswordHelper.VerifyPassword(dto.Password, donor.Password))
    //        {
    //            return new AuthResultDTO
    //            {
    //                IsValid = true,
    //                Role = "Donor",
    //                Id = donor.DonorId
    //            };
    //        }


    //        var recipient = await _userRepository.GetRecipientByEmailAsync(dto.Email);
    //        if (recipient != null && PasswordHelper.VerifyPassword(dto.Password, recipient.Password))
    //        {
    //            return new AuthResultDTO
    //            {
    //                IsValid = true,
    //                Role = "Recipient",
    //                Id = recipient.RecipientId
    //            };
    //        }

    //        return null;
    //    }
    //}

    public class AuthService : IAuthService
    {
        private readonly BloodDonationSystemContext _context;

        public AuthService(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<AuthResultDTO> LoginAsync(LoginDTO loginDTO)
        {
            if (loginDTO == null)
            {
                return new AuthResultDTO { Success = false, Message = "Login data is required." };
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

            if (user == null || !PasswordHelper.VerifyPassword(loginDTO.Password, user.Password))
            {
                return new AuthResultDTO { Success = false, Message = "Invalid email or password." };
            }

            return new AuthResultDTO
            {
                Success = true,
                UserID = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
        }
    }
}