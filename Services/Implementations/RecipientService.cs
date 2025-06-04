using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    //public class RecipientService : IRecipientService
    //{
    //    private readonly IRecipientRepository _recipientRepository;
    //    private readonly IEmailService _emailService;
    //    private readonly BloodDonationSystemContext _context;
    //    public RecipientService(IRecipientRepository recipientRepository, IEmailService emailService, BloodDonationSystemContext context)
    //    {
    //        _recipientRepository = recipientRepository;
    //        _emailService = emailService;
    //        _context = context;
    //    }

    //    public async Task<bool> RegisterRecipientAsync(RecipientRegisterDTO dto)
    //    {
    //        var existingRecipient = await _recipientRepository.GetRecipientByEmailAsync(dto.Email);
    //        if(existingRecipient != null)
    //        {
    //            return false;
    //        }
    //        var newRecipient = new Recipient
    //        {
    //            RecipientId = GenerateRecipientID(),
    //            FullName = dto.Name,
    //            Email = dto.Email,
    //            Gender = dto.Gender,
    //            Address = dto.Address,
    //            Phone = dto.Phone,
    //            DateOfBirth = dto.DateOfBirth,
    //            Longitude = dto.Longitude,
    //            Latitude = dto.Latitude,
    //            BloodType = dto.BloodType,
    //            MedicalCondition = dto.MedicalCondition,
    //            Password = PasswordHelper.HashPassword(dto.Password),
    //        };
    //        await _recipientRepository.AddAsync(newRecipient);
    //        var saved = await _recipientRepository.SaveChangesAsync();
    //        if (saved)
    //        {
    //            await _emailService.SendEmailAsync(
    //                toEmail: dto.Email,
    //                subject: "Welcome to DuyBranch Recipient Community!",
    //                body: $"Dear {dto.Name},\n\nThank you for registering as a recipient with DuyBranch. We are here to support you in your time of need.\n\nBest regards,\nDuyBranch Team"
    //            );
    //        }
    //        return true;
    //    }

    //    private int GenerateRecipientID()
    //    {
    //        var lastRecipientID = _context.Recipients.OrderByDescending(r => r.RecipientId).Select(r => r.RecipientId)
    //            .FirstOrDefault();
    //        if (lastRecipientID == 0)
    //        {
    //            return 1;
    //        }
    //        return lastRecipientID + 1;
    //    }

    //}

    public class RecipientService : IRecipientService
    {
        private readonly IRecipientRepository _recipientRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;

        public RecipientService(IRecipientRepository recipientRepository, IEmailService emailService, BloodDonationSystemContext context)
        {
            _recipientRepository = recipientRepository;
            _emailService = emailService;
            _context = context;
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

                var newUser = new User
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Gender = dto.Gender,
                    DateOfBirth = dto.DateOfBirth,
                    Address = dto.Address,
                    Password = PasswordHelper.HashPassword(dto.Password),
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude
                };

                await _recipientRepository.AddUserAsync(newUser);
                await _recipientRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Recipient"
                };

                var newRecipient = new Recipient
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    MedicalCondition = dto.MedicalCondition
                };

                await _recipientRepository.AddUserRoleAsync(userRole);
                await _recipientRepository.AddRecipientAsync(newRecipient);

                var saved = await _recipientRepository.SaveChangesAsync();
                if (saved)
                {
                    await transaction.CommitAsync();
                    await _emailService.SendEmailAsync(
                        toEmail: dto.Email,
                        subject: "Welcome to DuyBranch Recipient Community!",
                        body: $"Dear {dto.FullName},\n\nThank you for registering as a recipient with DuyBranch. We are here to support you.\n\nBest regards,\nDuyBranch Team"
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
