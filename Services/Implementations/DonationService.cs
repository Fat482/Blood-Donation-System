using DuyBranch.Data;
using System.Drawing;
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

        public async Task<DonationEligibilityDTO> GetDonationEligibilityAsync(int userId)
        {
            var donor = await _context.Donors
                .FirstOrDefaultAsync(d => d.UserId == userId);
            // Xử lý trường hợp không tìm thấy donor hoặc chưa hiến máu lần nào
            if (donor == null || donor.LastDonationDate == null)
            {
                return new DonationEligibilityDTO
                {
                    CanDonateAgain = true,
                    Message = "Bạn chưa có lịch sử hiến máu. Hãy tham gia hiến máu ngay!",
                    LastDonationDate = null,
                    NextEligibleDate = null
                };
            }
            var lastDonationDate = donor?.LastDonationDate;
            var daysSinceLastDonation = lastDonationDate.HasValue ? (DateTime.UtcNow.AddHours(7) - lastDonationDate.Value).TotalDays : double.MaxValue;
            var nextEligibleDate = lastDonationDate.HasValue ? lastDonationDate.Value.AddDays(84) : (DateTime?)null;

            var result = new DonationEligibilityDTO
            {
                LastDonationDate = lastDonationDate,
                NextEligibleDate = nextEligibleDate
            };

            if (daysSinceLastDonation >= 84)
            {
                result.CanDonateAgain = true;
                result.Message = "Bạn đã đủ điều kiện để hiến máu. Hãy đặt lịch ngay!";
            }
            else
            {
                result.CanDonateAgain = false;
                result.Message = $"Bạn cần đợi thêm {84 - (int)daysSinceLastDonation} ngày nữa để đủ điều kiện hiến máu.";
            }
            return result;
        }
    }
}
