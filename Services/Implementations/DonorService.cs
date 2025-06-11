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
        private readonly IDonorRepository _donorRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;

        public DonorService(IDonorRepository donorRepository, IEmailService emailService, BloodDonationSystemContext context, IGeocodingService geocodingService)
        {
            _donorRepository = donorRepository;
            _emailService = emailService;
            _context = context;
            _geocodingService = geocodingService;
        }
        private int GenerateDonorID()
        {
            var lastID = _context.Users.OrderByDescending(d => d.UserId).Select(d => d.UserId)
                .FirstOrDefault();
            if (lastID == 0)
            {
                return 1;
            }
            return lastID + 1;
        }
        private string ComposeFullAddress(DonorRegisterDTO dto) {
            return $"{dto.Address}, {dto.District}, TP Hồ Chí Minh";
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
                var existingUser = await _donorRepository.GetUserByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    return false;
                }

                string fullAddress = ComposeFullAddress(dto);
                if(fullAddress == null) return false; 

                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);
                if (lat == null || lng == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var newUser = new User
                {
                    UserId = GenerateDonorID(),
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

                await _donorRepository.AddUserAsync(newUser);
                await _donorRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Donor"
                };
                await _donorRepository.AddUserRoleAsync(userRole);
                await _donorRepository.SaveChangesAsync();

                var newDonor = new Donor
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    LastDonationDate = dto.LastDonationDate
                };
                await _donorRepository.AddDonorAsync(newDonor);
                var saved = await _donorRepository.SaveChangesAsync();
                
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

