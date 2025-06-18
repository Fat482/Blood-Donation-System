using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using MimeKit.Cryptography;

namespace DuyBranch.Services.Implementations
{
    public class BloodScheduleService : IBloodScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public BloodScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }
        public async Task<string> RegisterScheduleAsync(BloodScheduleRegistrationDTO dto)
        {
            if (dto.Role != "Donor" && dto.Role != "Recipient")
                return "Invalid role";

            bool hasConflict = await _scheduleRepository.IsScheduleConflictAsync(
                dto.UserId,
                dto.Date,
                dto.StartTime,
                dto.EndTime
            );

            if (hasConflict)
                return "Schedule conflict detected. Please choose a different time.";

            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                StaffId = dto.StaffId,
                Type = dto.Role == "Donor" ? "Donation" : "Transfusion",
                Location = dto.Location,
                Notes = dto.Notes,
                Status = "Scheduled",
                DonorId = dto.Role == "Donor" ? dto.UserId : null,
                RecipientId = dto.Role == "Recipient" ? dto.UserId : null
            };


            await _scheduleRepository.AddScheduleAsync(schedule);
            bool success = await _scheduleRepository.SaveChangesAsync();
            return success ? "Successful." : "Fail";
        }
    }
}
