using System;
using System.Threading.Tasks;
using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class ReminderService : IReminderService
    {
        private readonly IReminderRepository _reminderRepository;

        public ReminderService(IReminderRepository reminderRepository)
        {
            _reminderRepository = reminderRepository;
        }
        public async Task<DonationEligibilityDTO> CheckDonationReminderAsync(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("ID người dùng không hợp lệ.");
            }

            var donor = await _reminderRepository.GetDonorByUserIdAsync(userId);

            if(donor == null || donor.LastDonationDate == null )
            {
                return new DonationEligibilityDTO
                {
                    CanDonateAgain = false,
                    Message = "Bạn chưa có lịch sử hiến máu. Bạn có thể hiến máu ngay bây giờ!",
                    LastDonationDate = null,
                    NextEligibleDate = null,
                    IsReminderSent = false
                };
            }

            var lastDonationDate = donor.LastDonationDate;
            var daysSinceLastDonation = lastDonationDate.HasValue ? (DateTime.UtcNow.AddHours(7) - lastDonationDate.Value).TotalDays : 0;
            var nextEligibleDate = lastDonationDate.HasValue ? lastDonationDate.Value.AddDays(84) : (DateTime?)null;

            var result = new DonationEligibilityDTO
            {
                LastDonationDate = lastDonationDate,
                NextEligibleDate = nextEligibleDate,
                IsReminderSent = false
            };

            if (daysSinceLastDonation >= 84)
            {
                result.CanDonateAgain = true;
                result.Message = "Bạn có thể hiến máu ngay bây giờ!";
                result.IsReminderSent = await SaveReminderAsync(donor.UserId, result.Message);
            }
            else
            {
                result.CanDonateAgain = false;
                result.Message = $"Bạn cần đợi thêm {84 - (int)daysSinceLastDonation} ngày để đủ điều kiện hiến máu.";
                result.IsReminderSent = false;
            }

            return result;

        }

        private async Task<bool> SaveReminderAsync(int donorId, string message)
        {
            var existingReminder = await _reminderRepository.GetUnreadReminderByDonorIdAsync(donorId);
            if (existingReminder == null)
            {
                var reminder = new Reminder
                {
                    DonorId = donorId,
                    Message = message,
                    ReminderDate = DateTime.UtcNow.AddHours(7),
                    IsRead = false
                };

                await _reminderRepository.AddReminderAsync(reminder);
                await _reminderRepository.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
