    using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class RegisterService : IRegisterService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailTempRenderer _emailTempRenderer;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;
        private readonly IRecipientRepository _recipientRepository;
        private readonly CommonMethod _commonMethod;

        public RegisterService(IUserRepository userRepository, IEmailTempRenderer emailTempRenderer,
            BloodDonationSystemContext context, IGeocodingService geocodingService, IRecipientRepository recipientRepository, CommonMethod commonMethod)
        {
            _userRepository = userRepository;
            _emailTempRenderer = emailTempRenderer;
            _context = context;
            _geocodingService = geocodingService;
            _recipientRepository = recipientRepository;
            _commonMethod = commonMethod;
        }

        public async Task<bool> RegisterUserAsync(UserRegisterDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            try
            {
                var existingUser = await _userRepository.GetUserByEmailOrPhoneAsync(dto.Email, dto.Phone);
                if (existingUser != null)
                {
                    throw new InvalidOperationException("Email hoặc Số Điện Thoại đã được đăng ký trong hệ thống.");
                }
                string fullAddress = _commonMethod.ComposeFullAddress(dto.Address, dto.District);

                if (string.IsNullOrEmpty(fullAddress))
                    throw new InvalidOperationException("Địa chỉ không hợp lệ.");

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);

                if (lat == null || lng == null)
                {
                    throw new InvalidOperationException("Không tìm được toạ độ GPS cho địa chỉ.");
                }
                var newUser = new User
                {
                    //UserId = GenerateID(), id tự tăng trong db nên không cần để 
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Gender = dto.Gender,
                    DateOfBirth = dto.DateOfBirth,
                    Address = fullAddress,
                    Password = PasswordHelper.HashPassword(dto.Password),
                    Latitude = (decimal)lat,
                    Longitude = (decimal)lng
                };
                await _userRepository.AddUserAsync(newUser);
                await _userRepository.SaveChangesAsync();
                var roles = new List<UserRole>
                {
                    new UserRole { UserId = newUser.UserId, Role = "Recipient" },
                    new UserRole { UserId = newUser.UserId, Role = "Donor" }
                };
                await _context.UserRoles.AddRangeAsync(roles);
                await _context.SaveChangesAsync();
                var newRecipient = new Recipient
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    MedicalCondition = dto.MedicalCondition
                };
                await _userRepository.AddRecipientAsync(newRecipient);
                var newDonor = new Donor
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    LastDonationDate = dto.LastDonationDate
                };
                await _userRepository.AddDonorAsync(newDonor);
                var saved = await _userRepository.SaveChangesAsync();
                if (!saved) throw new InvalidOperationException("Không thể lưu dữ liệu mới vào cơ sở dữ liệu.");

                var model = new
                {
                    FullName = newUser.FullName,
                    Email = newUser.Email,
                    BloodType = dto.BloodType,
                };
                await _emailTempRenderer.SendRenderedEmailTemplateAsync("Chào mừng", newUser.Email, model);

                return true;
            }
            catch (DbUpdateException ex)
            {

                Console.WriteLine($"Lỗi cơ sở dữ liệu đăng ký người nhận máu: {ex.InnerException?.Message ?? ex.Message}");
                throw;

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Lỗi đăng ký người nhận máu: {ex.Message}");
                throw;

            }
        }

        public async Task<Recipient?> GetRecipientByUserIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID người nhận máu không hợp lệ", nameof(id));
            }
            return await _recipientRepository.GetRecipientByUserIdAsync(id);
        }



    }
}
