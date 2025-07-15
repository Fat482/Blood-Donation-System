using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class DonationService : IDonationService
    {
        private readonly IScheduleRepository _scheduleRepo;
        private readonly IDonationProcessRepository _donationRepo;
        private readonly IHealthScreeningRepository _screeningRepo;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepo;

        public DonationService(
            IScheduleRepository scheduleRepo,
            IDonationProcessRepository donationRepo,
            IHealthScreeningRepository screeningRepo,
            IEmailService emailService,
            IUserRepository userRepo)
        {
            _scheduleRepo = scheduleRepo;
            _donationRepo = donationRepo;
            _screeningRepo = screeningRepo;
            _emailService = emailService;
            _userRepo = userRepo;
        }

        public async Task<bool> ConfirmScheduleAsync(int scheduleId)
        {
            var schedule = await _scheduleRepo.GetQuery()
                .Where(s => s.ScheduleId == scheduleId)
                .Include(s => s.Donor) // Donor là User
                .FirstOrDefaultAsync();

            if (schedule == null || schedule.Type != "Donation")
                return false;

            schedule.Status = "Confirmed";
            await _scheduleRepo.UpdateAsync(schedule);

            if (schedule.DonorId != null && schedule.Donor?.Email != null)
            {
                await _emailService.SendConfirmationEmail(
                    schedule.ScheduleId,
                    schedule.Date,
                    schedule.Location,
                    schedule.Donor.Email  
                );
            }

            return true;
        }

        public async Task<bool> RecordHealthScreeningAsync(HealthScreeningDTO dto)
        {
            var screening = new HealthScreening
            {
                DonorId = dto.DonorId,
                StaffId = dto.StaffId,
                ScreeningDate = DateTime.Now,
                Result = dto.Result,
                BloodPressure = dto.BloodPressure,
                HemoglobinLevel = dto.HemoglobinLevel,
                Weight = dto.Weight,
                Notes = dto.Notes
            };

            await _screeningRepo.AddAsync(screening);
            return true;
        }

        public async Task<bool> RecordDonationAsync(RecordDonationDTO dto)
        {
            var schedule = await _scheduleRepo.GetByIdAsync(dto.ScheduleId);
            if (schedule == null || schedule.Status != "Confirmed" || schedule.DonorId != dto.DonorId) return false;

            var donation = new DonationProcess
            {
                DonorId = dto.DonorId,
                ScheduleId = dto.ScheduleId,
                StaffId = dto.StaffId,
                DonationDate = DateOnly.FromDateTime(DateTime.Now),
                Volume = dto.Volume,
                Notes = dto.Notes
            };

            await _donationRepo.AddAsync(donation);

            schedule.Status = "Completed";
            await _scheduleRepo.UpdateAsync(schedule);

            //thêm 1 khúc code logic đển gán lastdonation cho donor
            //1 cách tự động
            var user = await _userRepo.GetByIdWithDetailsAsync(dto.DonorId);
            user.Donor.LastDonationDate = DateTime.Now;
            await _userRepo.SaveChangesAsync();

            return true;
        }
    }
}

