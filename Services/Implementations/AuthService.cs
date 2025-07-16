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
                return new AuthResultDTO { Success = false, Message = "Dữ liệu đăng nhập là bắt buộc" };
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

            if (user == null || !PasswordHelper.VerifyPassword(loginDTO.Password, user.Password))
            {
                return new AuthResultDTO { Success = false, Message = "Email hoặc mật khẩu không hợp lệ."};
                }

            var userRoleName = await _context.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Select(ur => ur.Role)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(userRoleName))
            {
                return new AuthResultDTO { Success = false, Message = "Người dùng không được chỉ định vai trò." };
            }



            return new AuthResultDTO
            {
                Success = true,
                Message = "Đăng nhập thành công.",
                UserID = user.UserId,
                Role = userRoleName,
                FullName = user.FullName,
                Email = user.Email,
               
            };
        }
    }
}
