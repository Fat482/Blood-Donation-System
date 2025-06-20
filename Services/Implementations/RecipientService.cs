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
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        private readonly IGeocodingService _geocodingService;
        private readonly IRecipientRepository _recipientRepository;

        public RecipientService(IUserRepository userRepository, IEmailService emailService, 
            BloodDonationSystemContext context, IGeocodingService geocodingService, IRecipientRepository recipientRepository)
        {
            _userRepository = userRepository;
            _emailService = emailService;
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

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUser = await _userRepository.GetRecipientByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    Console.WriteLine("❌ Email already exists.");
                    return false;
                }
                string fullAddress = ComposeFullAddress(dto);
                Console.WriteLine("📌 FullAddress: " + fullAddress);
                if (fullAddress == null) return false;
  
                var (lat, lng) = await _geocodingService.GetCoordinatesAsync(fullAddress); //Hay lỗi
                Console.WriteLine($"📍 Coordinates: lat = {lat}, lng = {lng}");
                if (lat == null || lng == null)
                {
                    Console.WriteLine("❌ Could not resolve address to coordinates.");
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

        public async Task<Recipient?> GetRecipientByUserIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid recipient ID", nameof(id));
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
