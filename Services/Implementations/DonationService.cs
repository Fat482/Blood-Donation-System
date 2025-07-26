using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class DonationService : IDonationService
    {
        private readonly IScheduleRepository _scheduleRepo;
        private readonly IDonationProcessRepository _donationRepo;
        private readonly IHealthScreeningRepository _screeningRepo;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepo;
        private readonly IBloodUnitRepository _bloodUnitRepo;
        public DonationService(
            IScheduleRepository scheduleRepo,
            IDonationProcessRepository donationRepo,
            IHealthScreeningRepository screeningRepo,
            IEmailService emailService,
            IUserRepository userRepo,
            IBloodUnitRepository bloodUnitRepo)
        {
            _scheduleRepo = scheduleRepo;
            _donationRepo = donationRepo;
            _screeningRepo = screeningRepo;
            _emailService = emailService;
            _userRepo = userRepo;
            _bloodUnitRepo = bloodUnitRepo;
        }

        public async Task ConfirmScheduleAsync(int scheduleId)
        {
            var schedule = await _scheduleRepo.GetScheduleWithDonorAsync(scheduleId);


            if (schedule == null)
                throw new KeyNotFoundException("Lịch hẹn không tồn tại.");

            if (schedule.Type != "Donation")
                throw new InvalidOperationException("Lịch hẹn không hợp lệ.");

            schedule.Status = "Confirmed";
            await _scheduleRepo.UpdateAsync(schedule);

            if (schedule.Donor?.Email != null)
            {
                await _emailService.SendConfirmationEmail(
                    schedule.ScheduleId,
                    schedule.Date,
                    schedule.Location,
                    schedule.Donor.Email
                );
            }
            else
            {
                throw new InvalidOperationException("Email người hiến máu không hợp lệ.");
            }
        }

        public async Task RecordHealthScreeningAsync(HealthScreeningDTO dto)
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
            await _screeningRepo.SaveChangesAsync(); // Ensure save changes here.
        }

        public async Task RecordDonationAsync(RecordDonationDTO dto)
        {
            var schedule = await _scheduleRepo.GetByIdAsync(dto.ScheduleId);
            if (schedule == null)
                throw new KeyNotFoundException("Lịch hẹn không tồn tại.");

            if (schedule.Status != "Confirmed")
                throw new InvalidOperationException("Lịch hẹn chưa được xác nhận.");

            if (schedule.DonorId != dto.DonorId)
                throw new InvalidOperationException("DonorId không khớp với người đăng ký trong lịch.");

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

            // Cập nhật LastDonationDate cho donor
            var user = await _userRepo.GetByIdWithDetailsAsync(dto.DonorId);
            if (user == null || user.Donor == null)
                throw new KeyNotFoundException("Không tìm thấy thông tin người hiến máu.");

            user.Donor.LastDonationDate = DateTime.Now;
            await _userRepo.SaveChangesAsync();

            // Thêm BloodUnit
            var bloodType = user.Donor.BloodType;
            var newBloodUnit = new BloodUnit
            {
                BloodType = bloodType,
                DonationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(35),
                DonorId = dto.DonorId,
                Status = "Available",
                ComponentType = "Whole Blood",
                Volume = dto.Volume,
                ReservedForRequestId = null
            };
            await _bloodUnitRepo.AddAsync(newBloodUnit);
            await _bloodUnitRepo.SaveChangesAsync();
        }
    }
}
