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
        public async Task<string> RegisterScheduleAsync(BloodScheduleRegistrationDTO bloodScheduleRegistrationDTO)
        {
            if (bloodScheduleRegistrationDTO.Role != "Donor" && bloodScheduleRegistrationDTO.Role != "Recipient")
                return "Invalid role";

            bool hasConflict = await _scheduleRepository.IsScheduleConflictAsync(
                bloodScheduleRegistrationDTO.UserId,
                bloodScheduleRegistrationDTO.Date,
                bloodScheduleRegistrationDTO.StartTime,
                bloodScheduleRegistrationDTO.EndTime
            );

            if (hasConflict)
                return "Schedule conflict detected. Please choose a different time.";

            var schedule = new Schedule
            {
                Date = bloodScheduleRegistrationDTO.Date,
                StartTime = bloodScheduleRegistrationDTO.StartTime,
                EndTime = bloodScheduleRegistrationDTO.EndTime,
                StaffId = bloodScheduleRegistrationDTO.StaffId,
                Type = bloodScheduleRegistrationDTO.Role == "Donor" ? "Donation" : "Transfusion",
                Location = bloodScheduleRegistrationDTO.Location,
                Notes = bloodScheduleRegistrationDTO.Notes,
                Status = "Scheduled",
                DonorId = bloodScheduleRegistrationDTO.Role == "Donor" ? bloodScheduleRegistrationDTO.UserId : null,
                RecipientId = bloodScheduleRegistrationDTO.Role == "Recipient" ? bloodScheduleRegistrationDTO.UserId : null
            };


            await _scheduleRepository.AddScheduleAsync(schedule);
            bool success = await _scheduleRepository.SaveChangesAsync();
            return success ? "Successful." : "Fail";
        }
    }
}
