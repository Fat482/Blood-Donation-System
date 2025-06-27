using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Services.Implementations
{
    /*
     * Flow: Người dùng (recipient) được hệ thống lấy ra thông tin cần thiết gồm (latitude, longitude, blood type)
     * sau đó sẽ dựa trên bảng BloodCompatibilities để tìm ra các nhóm máu tương thích với điều kiện (IsCompatible = true).
     * Dựa trên những nhóm máu tương thích, tìm trong donor các người có nhóm máu trong nhóm máu tương thích,
     * từ đó xét thêm điều kiện về ngày hiến máu (LastDonationDate)
     * Sắp xết danh sách dựa trên khoảng cách từ recipient đến donor tăng dần   
     */
    public class DonorSearchService : IDonorSearchService
    {
        private readonly BloodDonationSystemContext _context;
        public DonorSearchService(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task<List<DonorResultDTO>> FindMatchingDonorsAsync(int UserId, decimal rangeInKm)
        {
            // lấy thông tin recipient 
            var recipient = await _context.Recipients
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == UserId);
            if (recipient == null || recipient.User.Latitude == null || recipient.User.Longitude == null)
            {
                return []; // Trả về danh sách rỗng nếu không tìm thấy recipient hoặc thông tin vị trí không đầy đủ
            }
            // lấy danh sách nhóm máu tương thích với recipient
            var compatibleBloodType = await _context.BloodCompatibilities
                .Where(bc => bc.BloodTypeRecipient == recipient.BloodType && bc.IsCompatible)
                .Select(bc => bc.BloodTypeDonor)
                .ToListAsync();
            var now = DateTime.UtcNow;
            // lấy danh sách người hiến có nhóm máu trong danh sách trên trong phạm vi rangeInKm
            var donors = await _context.Donors
                .Include(d => d.User)
                .Where(d => compatibleBloodType.Contains(d.BloodType)
                            && d.User.Latitude != null
                            && d.User.Longitude != null
                            && (d.LastDonationDate == null || EF.Functions.DateDiffDay(d.LastDonationDate.Value, now) >= 84))
                .ToListAsync();
            var result = new List<DonorResultDTO>();
            foreach (var donor in donors)
            {
                var distance = GeoHelper.CalculateDistance(
                    recipient.User.Latitude.Value,
                    recipient.User.Longitude.Value,
                    donor.User.Latitude.Value,
                    donor.User.Longitude.Value
                    );
                if (distance <= rangeInKm)
                {
                    result.Add(new DonorResultDTO
                    {
                        UserID = donor.User.UserId,
                        FullName = donor.User.FullName,
                        Phone = donor.User.Phone,
                        BloodType = donor.BloodType,
                        LastDonationDate = donor.LastDonationDate,
                        DistanceInKm = distance
                    });
                }
            }
            return result.OrderBy(d => d.DistanceInKm).ToList();
        }

    }
}
