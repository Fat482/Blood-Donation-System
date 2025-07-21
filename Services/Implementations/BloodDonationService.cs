namespace BloodDonationSupportSystem.Services.Implementations
{
    using BloodDonationSupportSystem.Data;
    using BloodDonationSupportSystem.Models.DTO;
    using BloodDonationSupportSystem.Models.Entities;
    using BloodDonationSupportSystem.Repositories.Interfaces;
    using BloodDonationSupportSystem.Services.Interfaces;

    public class BloodDonationService : IBloodDonationService
    {
        private readonly IRepository<BloodRequest> _bloodReqRepo;
        private readonly IRepository<Schedule> _scheduleRepo;
        private readonly IRepository<DonationProcess> _donationRepo;
        private readonly IRepository<BloodUnit> _bloodUnitRepo;
        private readonly IRepository<Donor> _donorRepo;

        public BloodDonationService(IRepository<BloodRequest> br,
                                     IRepository<Schedule> sch,
                                     IRepository<DonationProcess> dr,
                                     IRepository<BloodUnit> bu,
                                     IRepository<Donor> donorRepo)
        {
            _bloodReqRepo = br;
            _scheduleRepo = sch;
            _donationRepo = dr;
            _bloodUnitRepo = bu;
            _donorRepo = donorRepo;
        }

        public async Task<int> CreateBloodRequestAsync(BloodRequestDTO dto)
        {
            var req = new BloodRequest
            {
                RecipientId = dto.RecipientID,
                BloodType = dto.BloodType,
                Quantity = dto.Quantity,
                RequestDate = DateTime.UtcNow,
                EmergencyLevel = dto.EmergencyLevel.ToString(),
                Status = "Pending"
            };
            await _bloodReqRepo.AddAsync(req);
            await _bloodReqRepo.SaveChangesAsync();
            return req.RequestId;
        }

        public async Task<int> ScheduleDonationAsync(ScheduleDonationDTO dto)
        {
            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Type = "Donation",
                DonorId = dto.DonorId,
                StaffId = dto.StaffId,
                Location = dto.Location,
                Status = "Scheduled",
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes
            };
            await _scheduleRepo.AddAsync(schedule);
            await _scheduleRepo.SaveChangesAsync();
            return schedule.ScheduleId;
        }

        public async Task<int> RecordDonationAsync(RecordDonationDTO dto)
        {
            // 1. Kiểm tra schedule
            var schedule = await _scheduleRepo.GetAsync(dto.ScheduleId);
            if (schedule == null || schedule.DonorId != dto.DonorId || schedule.Status != "Scheduled")
                throw new InvalidOperationException("Lịch trình không hợp lệ hoặc đã được xử lý.");

            // 2. Lấy nhóm máu của donor
            var donor = await _donorRepo.GetAsync(dto.DonorId);
            if (donor == null)
                throw new KeyNotFoundException("Không tìm thấy người hiến tặng.");

            if (string.IsNullOrWhiteSpace(donor.BloodType))
                throw new InvalidOperationException("Người hiến máu phải có nhóm máu hợp lệ trước khi ghi nhận hiến máu.");

            // 3. Tạo BloodUnit
            var bloodUnit = new BloodUnit
            {
                BloodType = donor.BloodType,            // <-- dùng BloodType của donor
                DonationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(42),
                DonorId = dto.DonorId,
                Status = "Available",
                ComponentType = dto.ComponentType
            };
            await _bloodUnitRepo.AddAsync(bloodUnit);

            // 4. Ghi DonationProcess
            var donation = new DonationProcess
            {
                DonorId = dto.DonorId,
                ScheduleId = dto.ScheduleId,
                DonationDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Volume = dto.Volume,
                StaffId = dto.StaffId
            };
            await _donationRepo.AddAsync(donation);

            // 5. Cập nhật schedule
            schedule.Status = "Completed";
            _scheduleRepo.Update(schedule);

            // 6. Lưu thay đổi
            await _bloodUnitRepo.SaveChangesAsync();

            return donation.DonationId;
        }
    }
}