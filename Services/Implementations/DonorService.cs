using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using DuyBranch.Helper;
using DuyBranch.Data;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class DonorService : IDonorService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailTempRenderer _emailTempRenderer;
        private readonly CommonMethod _commonMethod;
        private readonly IGeocodingService _geocodingService;
        private readonly BloodDonationSystemContext _context;
        public DonorService(IUserRepository userRepository, IEmailTempRenderer emailTempRenderer , CommonMethod commonMethod, IGeocodingService geocodingService, BloodDonationSystemContext context)
        {
            _userRepository = userRepository;
            _emailTempRenderer = emailTempRenderer;
            _commonMethod = commonMethod;
            _geocodingService = geocodingService;
            _context = context;
        }
        private int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) return age--;
            return age;
        }
        public async Task<bool> RegisterDonorAsync(DonorRegisterDTO dto)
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

                var age = CalculateAge(dto.DateOfBirth.ToDateTime(TimeOnly.MinValue));
                if (age < 18) throw new InvalidOperationException("Chưa đủ tuổi để đăng kí. Hẹn bạn lần sau.");

                string fullAddress = _commonMethod.ComposeFullAddress(dto.Address, dto.District);
                if(string.IsNullOrEmpty(fullAddress)) 
                    throw new InvalidOperationException("Địa chỉ không hợp lệ.");

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);
                if (lat == null || lng == null)
                {
                    throw new InvalidOperationException("Không tìm được toạ độ GPS cho địa chỉ.");
                }

                var newUser = new User
                {
                    UserId = _commonMethod.GenerateID(),
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Gender = dto.Gender,
                    DateOfBirth = dto.DateOfBirth,
                    Address = fullAddress,
                    Longitude = (decimal) lng,
                    Latitude = (decimal) lat,
                    Password = PasswordHelper.HashPassword(dto.Password),
                };

                await _userRepository.AddUserAsync(newUser);
                await _userRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Donor"
                };
                await _userRepository.AddUserRoleAsync(userRole);
                await _userRepository.SaveChangesAsync();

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
               
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
                Console.WriteLine($"Database error registering donor: {ex.InnerException?.Message ?? ex.Message}");
                throw;
=======
>>>>>>> Stashed changes
                Console.WriteLine($"Lỗi cơ sở dữ liệu khi đăng ký người hiến máu: {ex.InnerException?.Message ?? ex.Message}");
                return false;
>>>>>>> dab0244fe3dd097d78424fe4ff05c1d6de42a7dd
            }
            catch (Exception ex)
            {
               
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
                Console.WriteLine($"Error registering donor: {ex.Message}");
                throw;
=======
>>>>>>> Stashed changes
                Console.WriteLine($"Lỗi đăng ký người hiến máu: {ex.Message}");
                return false;
>>>>>>> dab0244fe3dd097d78424fe4ff05c1d6de42a7dd
            }
        }   
    }
}

