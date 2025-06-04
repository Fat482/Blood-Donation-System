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
                Message = "Login successful.",
                UserID = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
        }
    }
}