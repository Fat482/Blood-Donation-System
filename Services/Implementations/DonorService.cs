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
        private readonly IEmailService _emailService;
        private readonly CommonMethod _commonMethod;
        private readonly IGeocodingService _geocodingService;
        private readonly BloodDonationSystemContext _context;
        public DonorService(IUserRepository userRepository, IEmailService emailService, CommonMethod commonMethod, IGeocodingService geocodingService, BloodDonationSystemContext context)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _commonMethod = commonMethod;
            _geocodingService = geocodingService;
            _context = context;
        }

        public async Task<bool> RegisterDonorAsync(DonorRegisterDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUser = await _userRepository.GetDonorByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    return false;
                }

                string fullAddress = _commonMethod.ComposeFullAddress(dto.Address, dto.District);
                if(fullAddress == null) return false; 

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);
                if (lat == null || lng == null)
                {
                    await transaction.RollbackAsync();
                    return false;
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
                
                if (saved)
                {
                    await transaction.CommitAsync();
                    await _emailService.SendEmailAsync(
                        toEmail: dto.Email,
                        subject: "Welcome to Donor Community!",
                        body: $"Dear {dto.FullName},\n\nThank you for registering as a donor with Blood Donation System. Your support is invaluable to us and the community.\n\nBest regards,\nTeam Leader"
                    );
                    return true;
                }

                await transaction.RollbackAsync();
                return false;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Database error registering donor: {ex.InnerException?.Message ?? ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error registering donor: {ex.Message}");
                return false;
            }
        }
    }
}

