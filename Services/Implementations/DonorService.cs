using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using DuyBranch.Helper;
using DuyBranch.Data;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    //public class DonorService : IDonorService
    //{
    //    private readonly IDonorRepository _donorRepository;
    //    private readonly IEmailService _emailService;
    //    private readonly BloodDonationSystemContext _context;
    //    public DonorService(IDonorRepository donorRepository, IEmailService emailService, BloodDonationSystemContext context)
    //    {
    //        _donorRepository = donorRepository;
    //        _emailService = emailService;
    //        _context = context;
    //    }
    //    private int GenerateDonorID()
    //    {
    //        var lastDonorID = _context.Donors.OrderByDescending(d => d.DonorId).Select(d => d.DonorId)
    //            .FirstOrDefault();
    //        if (lastDonorID == 0)
    //        {
    //            return 1;
    //        }
    //        return lastDonorID + 1;
    //    }
    //    public async Task<bool> RegisterDonorAsync(DonorRegisterDTO dto)
    //    {
    //        var existingDonor = await _donorRepository.GetDonorByEmailAsync(dto.Email);
    //        if (existingDonor != null)
    //        {
    //            return false;
    //        }
    //        var newDonor = new Donor
    //        {
    //            DonorId = GenerateDonorID(),
    //            FullName = dto.Name,
    //            Email = dto.Email,
    //            Phone = dto.Phone,
    //            Gender = dto.Gender,
    //            DateOfBirth = dto.DateOfBirth,
    //            Address = dto.Address,
    //            Password = PasswordHelper.HashPassword(dto.Password),
    //            Latitude = dto.Latitude,
    //            Longitude = dto.Longitude,
    //            BloodType = dto.BloodType,
    //            LastDonationDate = dto.LastDonationDate,
    //        };
    //        await _donorRepository.AddAsync(newDonor);
    //        var saved = await _donorRepository.SaveChangesAsync();
    //        if (saved)
    //        {
    //            await _emailService.SendEmailAsync(
    //                toEmail: dto.Email,
    //                subject: "Welcome to DuyBranch Donor Community!",
    //                body: $"Dear {dto.Name},\n\nThank you for registering as a donor with DuyBranch. Your support is invaluable to us and the community.\n\nBest regards,\nDuyBranch Team"
    //                );
    //        }
    //        return saved;
    //    }
    //}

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

                await _donorRepository.AddUserAsync(newUser);
                await _donorRepository.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    Role = "Donor"
                };

                var newDonor = new Donor
                {
                    UserId = newUser.UserId,
                    BloodType = dto.BloodType,
                    LastDonationDate = dto.LastDonationDate
                };

                await _donorRepository.AddUserRoleAsync(userRole);
                await _donorRepository.AddDonorAsync(newDonor);

                var saved = await _donorRepository.SaveChangesAsync();
                if (saved)
                {
                    await transaction.CommitAsync();
                    await _emailService.SendEmailAsync(
                        toEmail: dto.Email,
                        subject: "Welcome to DuyBranch Donor Community!",
                        body: $"Dear {dto.FullName},\n\nThank you for registering as a donor with DuyBranch. Your support is invaluable to us and the community.\n\nBest regards,\nDuyBranch Team"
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

