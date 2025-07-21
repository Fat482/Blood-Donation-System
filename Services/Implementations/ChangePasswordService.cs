using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class ChangePasswordService : IChangePasswordService
    {
        private readonly BloodDonationSystemContext _context;
        private readonly IEmailService _emailService;

        private readonly IMemoryCache _cache;


        public ChangePasswordService(BloodDonationSystemContext context, IEmailService emailService, IMemoryCache cache)
        {
            _context = context;
            _emailService = emailService;
            _cache = cache;
        }


        public async Task SendResetCodeAsync(ChangePasswordRequestDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.EmailOrPhone || u.Phone == dto.EmailOrPhone);

            if (user == null)
                throw new Exception("Người dùng không tồn tại.");

            var code = new Random().Next(100000, 999999).ToString();
            _cache.Set(dto.EmailOrPhone, code, TimeSpan.FromMinutes(5));


            var message = $"Mã xác thực đổi mật khẩu của bạn là: {code}";
            await _emailService.SendEmailAsync(user.Email, "Xác thực đổi mật khẩu", message);
        }

        public Task<bool> VerifyCodeAsync(VerifyResetCodeDTO dto)
        {
            if (_cache.TryGetValue(dto.EmailOrPhone, out string? storedCode))
            {
                return Task.FromResult(storedCode == dto.Code);
            }
            return Task.FromResult(false);
        }

        public async Task ResetPasswordAsync(ResetPasswordDTO dto)
        {
            if (!_cache.TryGetValue(dto.EmailOrPhone, out string? code))
            {
                Console.WriteLine($"Không tìm thấy mã xác thực cho: {dto.EmailOrPhone}");
                throw new Exception("Mã xác thực không đúng hoặc đã hết hạn.");
            }

            if (code != dto.Code)
            {
                Console.WriteLine($"Mã nhập: {dto.Code} | Mã lưu: {code}");
                throw new Exception("Mã xác thực không đúng.");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.EmailOrPhone || u.Phone == dto.EmailOrPhone);

            if (user == null)
                throw new Exception("Không tìm thấy người dùng.");

            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Exception("Xác nhận mật khẩu không khớp.");

            user.Password = PasswordHelper.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            _cache.Remove(dto.EmailOrPhone); // Xoá mã sau khi đổi
        }

        public async Task ChangePasswordWithCurrentAsync(ChangePasswordWithCurrentDTO dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            {
                throw new Exception("Người dùng không tồn tại.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
            {
                throw new Exception("Mật khẩu hiện tại không đúng.");
            }

            if (dto.NewPassword != dto.ConfirmPassword)
            {
                throw new Exception("Mật khẩu mới và xác nhận không khớp.");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
        }
    }
}
