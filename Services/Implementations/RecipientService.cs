using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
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
            var existingRecipient = await _recipientRepository.GetRecipientByEmailAsync(dto.Email);
            if(existingRecipient != null)
            {
                return false;
            }
            var newRecipient = new Recipient
            {
                RecipientId = GenerateRecipientID(),
                FullName = dto.Name,
                Email = dto.Email,
                Gender = dto.Gender,
                Address = dto.Address,
                Phone = dto.Phone,
                DateOfBirth = dto.DateOfBirth,
                Longitude = dto.Longitude,
                Latitude = dto.Latitude,
                BloodType = dto.BloodType,
                MedicalCondition = dto.MedicalCondition,
                Password = dto.Password,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
            };
            await _recipientRepository.AddAsync(newRecipient);
            var saved = await _recipientRepository.SaveChangesAsync();
            if (saved)
            {
                await _emailService.SendEmailAsync(
                    toEmail: dto.Email,
                    subject: "Welcome to DuyBranch Recipient Community!",
                    body: $"Dear {dto.Name},\n\nThank you for registering as a recipient with DuyBranch. We are here to support you in your time of need.\n\nBest regards,\nDuyBranch Team"
                );
            }
            return true;
        }

        private int GenerateRecipientID()
        {
            var lastRecipientID = _context.Recipients.OrderByDescending(r => r.RecipientId).Select(r => r.RecipientId)
                .FirstOrDefault();
            if (lastRecipientID == 0)
            {
                return 1;
            }
            return lastRecipientID + 1;
        }

    }
}
