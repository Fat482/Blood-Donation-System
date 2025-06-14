using System;
using System.Threading.Tasks;
using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    public class DonationService : IDonationService
    {
        private readonly BloodDonationSystemContext _context;
        public DonationService(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<DonationReminderDTO> CheckDonationReminderAsync(int userId)
        {
            if (userId <= 0) throw new ArgumentException("Invalid user ID.");
            var donor = await _context.Donors
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (donor == null)
            {
                return new DonationReminderDTO
                {
                    CanDonateAgain = true,
                    Message = "Bạn chưa có lịch sử hiến máu. Có thể hiến máu ngay!",
                    LastDonationDate = null,
                    NextEligibleDate = null,
                    IsReminderSent = false
                };
            }

            var lastDonationDate = donor.LastDonationDate;
            var daysSinceLastDonation = lastDonationDate.HasValue ? (DateTime.UtcNow.AddHours(7) - lastDonationDate.Value).TotalDays : 0; // Thêm múi giờ +07
            var nextEligibleDate = lastDonationDate.HasValue ? lastDonationDate.Value.AddDays(84) : (DateTime?)null;

            var result = new DonationReminderDTO
            {
                LastDonationDate = lastDonationDate,
                NextEligibleDate = nextEligibleDate,
                IsReminderSent = false // Giả sử không gửi nhắc nhở
            };

            if (daysSinceLastDonation >= 84)
            {
                result.CanDonateAgain = true;
                result.Message = "Bạn có thể hiến máu ngay!";
                result.IsReminderSent = await SaveReminderAsync(userId, result.Message);
            }
            else
            {
                result.CanDonateAgain = false;
                result.Message = $"Bạn cần đợi thêm {84 - (int)daysSinceLastDonation} ngày nữa để đủ điều kiện hiến máu.";
                result.IsReminderSent = false;

            }
            return result;
        }

        private async Task<bool> SaveReminderAsync(int userId, string message)
        {
            var existingReminder = await _context.Reminders
                                .FirstOrDefaultAsync(r => r.DonorId == userId && r.IsRead == false);

            if (existingReminder == null)
            {
                var reminder = new Reminder
                {
                    DonorId = userId,
                    Message = message,
                    ReminderDate = DateTime.UtcNow.AddHours(7),
                    IsRead = false
                };
                _context.Reminders.Add(reminder);
                await _context.SaveChangesAsync();
                return true;
            }
            return false; // Reminder already exists and is unread  
        }
    }
}
