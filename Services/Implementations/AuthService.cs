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
using DuyBranch.Repositories.Implementations;

namespace DuyBranch.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        /**
         * Handles user login by validating credentials and returning authentication result.
         * @param loginDTO - Contains user email and password.
         * @return AuthResultDTO - Contains success status, message, user details, and role.
         */
        public async Task<AuthResultDTO> LoginAsync(LoginDTO loginDTO)
        {
            if (loginDTO == null)
            {
                return new AuthResultDTO 
                { 
                    Success = false, 
                    Message = "Login data is required." 
                };
            }

            var user = await _authRepository.GetUserByEmailAsync(loginDTO.Email);

            if (user == null || !PasswordHelper.VerifyPassword(loginDTO.Password, user.Password))
            {
                return new AuthResultDTO 
                { 
                    Success = false, 
                    Message = "Invalid email or password." 
                };
            }

            var userRoleName = await _authRepository.GetUserRoleNameAsync(user.UserId);

            if (string.IsNullOrEmpty(userRoleName)) 
            {
                return new AuthResultDTO 
                { 
                    Success = false, 
                    Message = "User has no assigned role." 
                };
            }

            return new AuthResultDTO
            {
                Success = true,
                Message = "Login successful.",
                UserID = user.UserId,
                Role = userRoleName,
                FullName = user.FullName,
                Email = user.Email
            };
        }
    }
}