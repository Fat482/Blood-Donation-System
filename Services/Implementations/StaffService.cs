using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class StaffService : IStaffService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;
        private readonly CommonMethod _commonMethod;    
        public StaffService(IUserRepository userRepository, IEmailService emailService, BloodDonationSystemContext context, IGeocodingService geocodingService, CommonMethod commonMethod)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _context = context;
            _geocodingService = geocodingService;
            _commonMethod = commonMethod;
        }

        public async Task<bool> RegisterStaffAsync(StaffRegisterDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            try
            {
                var existingUser = await _userRepository.GetStaffByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    throw new InvalidOperationException("Email hoặc Phone đã tồn tại");
                }

                string fullAddress = _commonMethod.ComposeFullAddress(dto.Address, dto.District);
                if (fullAddress == null) throw new InvalidOperationException("Vui lòng nhập địa chỉ");

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);
                if (lat == null || lng == null)
                {
                    throw new InvalidOperationException("Không thể lấy được tọa độ của địa chỉ");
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
                    Longitude = (decimal)lng,
                    Latitude = (decimal)lat,
                    Password = PasswordHelper.HashPassword(dto.Password),
                };

                await _userRepository.AddUserAsync(newUser);
                await _userRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Staff"
                };
                await _userRepository.AddUserRoleAsync(userRole);
                await _userRepository.SaveChangesAsync();

                var newStaff = new Staff
                {
                   UserId = newUser.UserId,
                   Position = dto.Position
                };
                await _userRepository.AddStaffAsync(newStaff);
                var saved = await _userRepository.SaveChangesAsync();

                if (saved)
                {
                    await _emailService.SendEmailAsync(
                        toEmail: dto.Email,
                        subject: "Chào mừng đến với Cộng đồng Quản lý Máu",
                        body: $"Kính gửi {dto.FullName},\n\nCảm ơn bạn đã đăng ký làm nhân viên của Hệ thống hiến máu. Sự ủng hộ của bạn vô cùng quý giá đối với chúng tôi và cộng đồng.\n\nTrân trọng,\nTrưởng nhóm"
                    );
                    return true;
                }

                return false;
            }
            catch (DbUpdateException ex)
            {
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
                Console.WriteLine($"Database error registering staff: {ex.InnerException?.Message ?? ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registering staff: {ex.Message}");
                throw;
=======
>>>>>>> Stashed changes
                await transaction.RollbackAsync();
                Console.WriteLine($"Nhân viên đăng ký cơ sở dữ liệu lỗi: {ex.InnerException?.Message ?? ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Lỗi đăng ký nhân viên: {ex.Message}");
                return false;
>>>>>>> dab0244fe3dd097d78424fe4ff05c1d6de42a7dd
            }
        }
    }
}
