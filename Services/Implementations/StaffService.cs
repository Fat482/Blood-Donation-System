using DocumentFormat.OpenXml.Spreadsheet;
using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Packaging;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class StaffService : IStaffService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;
        private readonly CommonMethod _commonMethod;
        private readonly IStaffRepository _staffRepository;

        public StaffService(IUserRepository userRepository, IEmailService emailService, BloodDonationSystemContext context, IGeocodingService geocodingService, CommonMethod commonMethod, IStaffRepository staffRepository)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _context = context;
            _geocodingService = geocodingService;
            _commonMethod = commonMethod;
            _staffRepository = staffRepository;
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

                Console.WriteLine($"Nhân viên đăng ký cơ sở dữ liệu lỗi: {ex.InnerException?.Message ?? ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đăng ký nhân viên: {ex.Message}");
                throw;
            }
        }

        public async Task<List<StaffDTO>> GetAllStaffAsync()
        {
            var users = await _staffRepository.GetAllStaffAsync();

            return users.Select(u => new StaffDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Position = u.Staff?.Position ?? "Unknown",
                IsActive = u.IsActive
            }).ToList();

        }
        public async Task<StaffDTO?> GetStaffByIdAsync(int id)
        {
            var user = await _staffRepository.GetStaffByIdAsync(id);
            if (user == null) return null;

            return new StaffDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Position = user.Staff?.Position ?? "Unknown",
                IsActive = user.IsActive
            };
        }
        public async Task<List<StaffDTO>> SearchStaffByEmailAsync(string keyword)
        {
            var matchedUsers = await _staffRepository.SearchStaffByEmailKeywordAsync(keyword);

            return matchedUsers.Select(u => new StaffDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Position = u.Staff?.Position ?? "Unknown",
                IsActive = u.IsActive
            }).ToList();
        }
        public async Task<List<StaffDTO>> SearchStaffByFullNameAsync(string keyword)
        {
            var matchedUsers = await _staffRepository.SearchStaffByFullNameKeywordAsync(keyword);

            return matchedUsers.Select(u => new StaffDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Position = u.Staff?.Position ?? "Unknown",
                IsActive = u.IsActive
            }).ToList();
        }
        public async Task<bool> UpdateStaffAsync(StaffDTO dto)
        {
            var user = await _staffRepository.GetStaffByIdAsync(dto.UserId);
            if (user == null || user.Staff == null)
                return false;

            user.FullName = dto.FullName;
            user.Phone = dto.Phone;
            user.IsActive = dto.IsActive;
            user.Staff.Position = dto.Position;
            user.Address = dto.Address;
            user.Email = dto.Email;

            return await _staffRepository.UpdateStaffAsync(user);
        }
        public async Task<bool> DeleteStaffAsync(int id)
        {
            return await _staffRepository.DeleteStaffAsync(id);
        }

    }
}
