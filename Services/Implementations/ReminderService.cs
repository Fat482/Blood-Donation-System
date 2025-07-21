using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using MimeKit.Tnef;
using System;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class ReminderService : IReminderService
    {
        private readonly IReminderRepository _reminderRepository;
        private readonly IConfiguration _configuration;

        public ReminderService(IReminderRepository reminderRepository, IConfiguration configuration)
        {
            _reminderRepository = reminderRepository;
            _configuration = configuration;
        }
        public async Task<DonationEligibilityDTO> CheckDonationReminderAsync(int userId)
        {
            if (userId < 0)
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

            int minDays = _configuration.GetValue<int>("BloodDonationRules:MinDaysBetweenDonations", 84);

            var lastDonationDate = donor.LastDonationDate;
            var daysSinceLastDonation = lastDonationDate.HasValue ? (DateTime.UtcNow.AddHours(7) - lastDonationDate.Value).TotalDays : 0;
            var nextEligibleDate = lastDonationDate.HasValue ? lastDonationDate.Value.AddDays(minDays) : (DateTime?)null;

            var result = new DonationEligibilityDTO
            {
                LastDonationDate = lastDonationDate,
                NextEligibleDate = nextEligibleDate,
                IsReminderSent = false
            };


            if (daysSinceLastDonation >= minDays)
            {
                result.CanDonateAgain = true;
                result.Message = "Bạn có thể hiến máu ngay bây giờ!";
                result.IsReminderSent = await SaveReminderAsync(donor.UserId, result.Message);
            }
            else
            {
                int daysRemaining = minDays - (int)daysSinceLastDonation;
                result.CanDonateAgain = false;
                result.Message = $"Bạn cần đợi thêm {daysRemaining} ngày để đủ điều kiện hiến máu.";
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
