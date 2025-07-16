using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Implementations;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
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

        public async Task<List<RecipientDTO>> GetRecipientAsyncByKeyword(string keyword)
        {
            var users = await _recipientRepository.GetRecipientAsyncByKeyword(keyword);
            return users.Select(u => new RecipientDTO
            {
                UserId = u.UserId,
                FullName = u.User.FullName,
                DateOfBirth = u.User.DateOfBirth,
                Gender = u.User.Gender,
                BloodType = u.BloodType,
                Email = u.User.Email,
                Phone = u.User.Phone,
                Address = u.User.Address,
                MedicalCondition = u.MedicalCondition,
                IsActive = u.User.IsActive
            }).ToList();
        }

        public async Task<List<RecipientDTO>> GetAllRecipientsAsync()
        {
            var users = await _recipientRepository.GetAllRecipientsAsync();

            return users.Select(u => new RecipientDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address,
                BloodType = u.Recipient?.BloodType ?? "Không rõ"
            }).ToList();
        }

        public async Task<List<RecipientDTO>> GetAllRecipientsIsActiveAsync()
        {
            var users = await _recipientRepository.GetAllRecipientsIsActiveAsync();

            return users.Select(u => new RecipientDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                DateOfBirth = u.DateOfBirth,
                Gender = u.Gender ?? "Không rõ",
                MedicalCondition = u.Recipient?.MedicalCondition ?? "Không rõ",
                Phone = u.Phone,
                Address = u.Address ?? "Không rõ",
                BloodType = u.Recipient?.BloodType ?? "Không rõ",
                IsActive =u.IsActive
            }).ToList();
        }
    }
}
