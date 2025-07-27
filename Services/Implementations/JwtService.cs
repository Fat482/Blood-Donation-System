using System.IdentityModel.Tokens.Jwt;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;
using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BloodDonationSupportSystem.Services.Implementations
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

        public async Task<BaseLoginResponseDTO?> AuthenticateAsync(LoginDTO loginDTO)
        {
            if (string.IsNullOrWhiteSpace(loginDTO?.Email) || string.IsNullOrWhiteSpace(loginDTO.Password))
            {
                return null;
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDTO.Email);
            if (user == null || !PasswordHelper.VerifyPassword(loginDTO.Password, user.Password) || !user.IsActive)
            {
                return null;
            }

            var userRoleName = await _context.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Select(ur => ur.Role)
                .FirstOrDefaultAsync();

            var staffPosition = await _context.Staffs
                .Where(s => s.UserId == user.UserId)
                .Select(s => s.Position)
                .FirstOrDefaultAsync();

            var bloodType = await _context.Donors
                .Where(d => d.UserId == user.UserId)
                .Select(d => d.BloodType)
                .FirstOrDefaultAsync();

            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = _configuration["JwtConfig:Key"];
            var tokenValidityInMinutes = _configuration.GetValue<int>("JwtConfig:TokenValidityInMinutes");
            var tokenExpiration = DateTime.UtcNow.AddMinutes(tokenValidityInMinutes);

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, user.FullName ?? string.Empty),
                };

            if (!string.IsNullOrEmpty(userRoleName))
                claims.Add(new Claim(ClaimTypes.Role, userRoleName));
            if (!string.IsNullOrEmpty(staffPosition))
                claims.Add(new Claim("Position", staffPosition));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = tokenExpiration,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            var baseInfo = new
            {
                user.UserId,
                user.FullName,
                user.DateOfBirth,
                user.Gender,
                user.Address,
                user.Phone
            };

            if (userRoleName == "Donor" || userRoleName == "Recipient")
            {
                return new MemberLoginResponseDTO
                {
                    AccessToken = accessToken,
                    Email = loginDTO.Email,
                    UserID = baseInfo.UserId,
                    FullName = baseInfo.FullName,
                    BloodType = bloodType,
                    DateOfBirth = baseInfo.DateOfBirth,
                    Gender = baseInfo.Gender,
                    Address = baseInfo.Address,
                    Phone = baseInfo.Phone,
                    Role = userRoleName,
                    ExpiresIn = (int)(tokenExpiration - DateTime.UtcNow).TotalSeconds
                };
            }
            else
            {
                return new StaffLoginResponseDTO
                {
                    AccessToken = accessToken,
                    Email = loginDTO.Email,
                    UserID = baseInfo.UserId,
                    FullName = baseInfo.FullName,
                    DateOfBirth = baseInfo.DateOfBirth,
                    Gender = baseInfo.Gender,
                    Address = baseInfo.Address,
                    Phone = baseInfo.Phone,
                    Role = userRoleName,
                    StaffPosition = staffPosition,
                    ExpiresIn = (int)(tokenExpiration - DateTime.UtcNow).TotalSeconds
                };
            }
        }
    }
}
