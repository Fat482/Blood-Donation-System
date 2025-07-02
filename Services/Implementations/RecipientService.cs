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
    public class RecipientService : IRecipientService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailTempRenderer _emailTempRenderer;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;
        private readonly IRecipientRepository _recipientRepository;

        public RecipientService(IUserRepository userRepository, IEmailTempRenderer emailTempRenderer, 
            BloodDonationSystemContext context, IGeocodingService geocodingService, IRecipientRepository recipientRepository)
        {
            _userRepository = userRepository;
            _emailTempRenderer = emailTempRenderer;
            _context = context;
            _geocodingService = geocodingService;
            _recipientRepository = recipientRepository;
        }
        private int GenerateID()
        {
            var lastID = _context.Users.OrderByDescending(r => r.UserId).Select(r => r.UserId)
                .FirstOrDefault();
            if (lastID == 0)
            {
                return 1;
            }
            return lastID + 1;
        }
        private string ComposeFullAddress(RecipientRegisterDTO dto)
        {
            return $"{dto.Address}, {dto.District}, TP Hồ Chí Minh";
        }

        public async Task<bool> RegisterRecipientAsync(RecipientRegisterDTO dto)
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
                string fullAddress = ComposeFullAddress(dto);

                if (string.IsNullOrEmpty(fullAddress))
                    throw new InvalidOperationException("Địa chỉ không hợp lệ.");

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress); 
               
                if (lat == null || lng == null)
                {
                    throw new InvalidOperationException("Không tìm được toạ độ GPS cho địa chỉ.");
                }
                var newUser = new User
                {
                    UserId = GenerateID(),
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Gender = dto.Gender,
                    DateOfBirth = dto.DateOfBirth,
                    Address = fullAddress,
                    Password = PasswordHelper.HashPassword(dto.Password),
                    Latitude = (decimal) lat,
                    Longitude = (decimal) lng
                };
                await _userRepository.AddUserAsync(newUser);
                await _userRepository.SaveChangesAsync();
                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Recipient"
                };
                await _userRepository.AddUserRoleAsync(userRole);
                await _userRepository.SaveChangesAsync();
                var newRecipient = new Recipient
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    MedicalCondition = dto.MedicalCondition
                };
                await _userRepository.AddRecipientAsync(newRecipient);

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
                
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
                Console.WriteLine($"Database error registering recipient: {ex.InnerException?.Message ?? ex.Message}");
                throw;
=======
>>>>>>> Stashed changes
                Console.WriteLine($"Lỗi cơ sở dữ liệu đăng ký người nhận máu: {ex.InnerException?.Message ?? ex.Message}");
                return false;
>>>>>>> dab0244fe3dd097d78424fe4ff05c1d6de42a7dd
            }
            catch (Exception ex)
            {
                
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
                Console.WriteLine($"Error registering recipient: {ex.Message}");
                throw;
=======
>>>>>>> Stashed changes
                Console.WriteLine($"Lỗi đăng ký người nhận máu: {ex.Message}");
                return false;
>>>>>>> dab0244fe3dd097d78424fe4ff05c1d6de42a7dd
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

        public async Task<List<SearchRecipientDTO>> GetRecipientAsyncByKeyword(string keyword)
        {
            var users = await _recipientRepository.GetRecipientAsyncByKeyword(keyword);
            return users.Select(u => new SearchRecipientDTO
            {
                UserID = u.UserId,
                FullName = u.User.FullName,
                Email = u.User.Email,
            }).ToList();
        }
    }
}
