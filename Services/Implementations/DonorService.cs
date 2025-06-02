using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using DuyBranch.Helper;
using DuyBranch.Data;

namespace DuyBranch.Services.Implementations
{
    public class DonorService : IDonorService
    {
        private readonly IDonorRepository _donorRepository;
        private readonly IEmailService _emailService;
        private readonly BloodDonationSystemContext _context;
        public DonorService(IDonorRepository donorRepository, IEmailService emailService, BloodDonationSystemContext context)
        {
            _donorRepository = donorRepository;
            _emailService = emailService;
            _context = context;
        }
        private int GenerateDonorID()
        {
            var lastDonorID = _context.Donors.OrderByDescending(d => d.DonorId).Select(d => d.DonorId)
                .FirstOrDefault();
            if (lastDonorID == 0)
            {
                return 1;
            }
            return lastDonorID + 1;
        }
        public async Task<bool> RegisterDonorAsync(DonorRegisterDTO dto)
        {
            var existingDonor = await _donorRepository.GetDonorByEmailAsync(dto.Email);
            if (existingDonor != null)
            {
                return false;
            }
            var newDonor = new Donor
            {
                DonorId = GenerateDonorID(),
                FullName = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Address = dto.Address,
                Password = dto.Password,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                BloodType = dto.BloodType,
                LastDonationDate = dto.LastDonationDate,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
            };
            await _donorRepository.AddAsync(newDonor);
            var saved = await _donorRepository.SaveChangesAsync();
            if (saved)
            {
                await _emailService.SendEmailAsync(
                    toEmail: dto.Email,
                    subject: "Welcome to DuyBranch Donor Community!",
                    body: $"Dear {dto.Name},\n\nThank you for registering as a donor with DuyBranch. Your support is invaluable to us and the community.\n\nBest regards,\nDuyBranch Team"
                    );
            }
            return saved;
        }

        public async Task<bool> UpdateDonorAsync(string email, UpdateDonorDTO dto)
        {
            var existingDonor = await _donorRepository.GetDonorByEmailAsync(email);
            if (existingDonor == null)
            {
                return false;
            }
            else
            {
                existingDonor.FullName = dto.FullName;
                existingDonor.Phone = dto.Phone;
                existingDonor.Address = dto.Address;
                return true;
            }
            return false;
        }
    }
}

