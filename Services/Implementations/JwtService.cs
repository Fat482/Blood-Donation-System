using System.IdentityModel.Tokens.Jwt;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;
using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DuyBranch.Services.Implementations
{
    public class JwtService : IJwtService
    {
        private readonly BloodDonationSystemContext _context;
        private readonly IConfiguration _configuration;

        public JwtService(BloodDonationSystemContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<LoginResponseDTO?> AuthenticateAsync(LoginDTO loginDTO)
        {
            if (string.IsNullOrWhiteSpace(loginDTO?.Email) || string.IsNullOrWhiteSpace(loginDTO.Password))
            {
                return null;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDTO.Email);
            if (user == null || !PasswordHelper.VerifyPassword(loginDTO.Password, user.Password))
            {
                return null;
            }

            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = _configuration["JwtConfig:Key"];
            var tokenValidityInMinutes = _configuration.GetValue<int>("JwtConfig:TokenValidityInMinutes");
            var tokenExpiration = DateTime.UtcNow.AddMinutes(tokenValidityInMinutes);
            var userRoleName = await _context.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Select(ur => ur.Role)
                .FirstOrDefaultAsync();
            var staffPosition = await _context.Staffs
                .Where(s => s.UserId == user.UserId)
                .Select(s => s.Position)
                .FirstOrDefaultAsync();
            var address = await _context.Users
                .Where(u => u.UserId == user.UserId)
                .Select(u => u.Address)
                .FirstOrDefaultAsync();
            var phone = await _context.Users
                .Where(u => u.UserId == user.UserId)
                .Select(u => u.Phone)
                .FirstOrDefaultAsync();
            var gender = await _context.Users
                .Where(u => u.UserId == user.UserId)
                .Select(u => u.Gender)
                .FirstOrDefaultAsync();
            var dob = await _context.Users
                .Where(u => u.UserId == user.UserId)
                .Select(u => u.DateOfBirth)
                .FirstOrDefaultAsync();
            var bloodType = await _context.Donors
                .Where(d => d.UserId == user.UserId)
                .Select(d => d.BloodType)
                .FirstOrDefaultAsync();

            var tokenDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                    new Claim(ClaimTypes.Role, userRoleName),
                    new Claim("Position", staffPosition)
                }),
                Expires = tokenExpiration,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescription);
            var accessToken = tokenHandler.WriteToken(securityToken);

            return new LoginResponseDTO
            {
                AccessToken = accessToken,
                Email = loginDTO.Email,
                UserID = user.UserId,
                FullName = user.FullName,
                BloodType = bloodType,
                DateOfBirth = dob,
                Gender = gender,
                Address = address,
                Phone = phone,
                Role = userRoleName,
                StaffPosition = staffPosition,
                ExpiresIn = (int)(tokenExpiration - DateTime.UtcNow).TotalSeconds
            };
        }

    }
}
