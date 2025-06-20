using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using MimeKit.Cryptography;

namespace DuyBranch.Services.Implementations
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public Task<List<ScheduleDTO>> GetAllSchedulesAsync()
        {
            return _scheduleRepository.GetAllSchedulesAsync();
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

            var allStaff = await _scheduleRepository.GetAllStaffAsync();
            int? selectedStaffId = null;

            foreach (var staff in allStaff)
            {
                bool isBusy = await _scheduleRepository.IsStaffBusyAsync(
                    staff.UserId,
                    dto.Date,
                    dto.StartTime,
                    dto.EndTime);

                if (!isBusy)
                {
                    selectedStaffId = staff.UserId;
                    break;
                }
            }



            var schedule = new Schedule
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                StaffId = (int)selectedStaffId, 
                Type = dto.Role == "Donor" ? "Donation" : "Transfusion",
                Location = dto.Location,
                Notes = dto.Notes,
                Status = "Scheduled",
                DonorId = dto.Role == "Donor" ? dto.UserId : null,
                RecipientId = dto.Role == "Recipient" ? dto.UserId : null
            };

            await _scheduleRepository.AddScheduleAsync(schedule);
            bool success = await _scheduleRepository.SaveChangesAsync();

            if (success)
            {
                if (selectedStaffId != null)
                    return $"Successful. Staff {selectedStaffId} assigned.";
                else
                    return "Successful. No staff available at this time slot.";
            }

            return "Fail";
        }

    }
}
