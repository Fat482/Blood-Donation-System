using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class RecipientService : IRecipientService
    {
        private readonly IRecipientRepository _recipientRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;

        public RecipientService(IRecipientRepository recipientRepository, IEmailService emailService, BloodDonationSystemContext context, IGeocodingService geocodingService)
        {
            _recipientRepository = recipientRepository;
            _emailService = emailService;
            _context = context;
            _geocodingService = geocodingService;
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

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUser = await _recipientRepository.GetUserByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    return false;
                }
                string fullAddress = ComposeFullAddress(dto);
                if (fullAddress == null) return false;
  
                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress);
                if (lat == null || lng == null)
                {
                    await transaction.RollbackAsync();
                    return false;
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

                await _recipientRepository.AddUserAsync(newUser);
                await _recipientRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Recipient"
                };
                await _recipientRepository.AddUserRoleAsync(userRole);
                await _recipientRepository.SaveChangesAsync();
                var newRecipient = new Recipient
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    MedicalCondition = dto.MedicalCondition
                };
                await _recipientRepository.AddRecipientAsync(newRecipient);

                var saved = await _recipientRepository.SaveChangesAsync();
                if (saved)
                {
                    await transaction.CommitAsync();
                    await _emailService.SendEmailAsync(
                        toEmail: dto.Email,
                        subject: "Welcome to Recipient Community!",
                        body: $"Dear {dto.FullName},\n\nThank you for registering as a recipient with Blood Donation System. We are here to support you.\n\nBest regards,\nTeam Leader"
                    );
                    return true;
                }

                await transaction.RollbackAsync();
                return false;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Database error registering recipient: {ex.InnerException?.Message ?? ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error registering recipient: {ex.Message}");
                return false;
            }
        }
    }
}
