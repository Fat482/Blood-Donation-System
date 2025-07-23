using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Services.Implementations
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
        private readonly IGeocodingService _geocodingService;
        public DonorSearchService(BloodDonationSystemContext context, IGeocodingService geocodingService)
        {
            _context = context;
            _geocodingService = geocodingService;
        }
        public async Task<List<DonorResultDTO>> FindMatchingDonorsAsync(decimal rangeInKm, string address, string? inputBloodType = null, string? filterCompatibilityType = null)
        {
            
            if (string.IsNullOrEmpty(inputBloodType))
                throw new InvalidOperationException("Nhân viên phải nhập nhóm máu");

            var compatibilitiesQuery = _context.BloodCompatibilities
                .Where(bc => bc.BloodTypeRecipient == inputBloodType);
            if (!string.IsNullOrEmpty(filterCompatibilityType))
            {
                switch (filterCompatibilityType)
                {
                    case "red_cell":
                        compatibilitiesQuery = compatibilitiesQuery.Where(bc => bc.IsCompatible);
                        break;
                    case "plasma":
                        compatibilitiesQuery = compatibilitiesQuery.Where(bc => bc.IsPlasmaCompatible);
                        break;
                    case "platelet":
                        compatibilitiesQuery = compatibilitiesQuery.Where(bc => bc.IsPlateletsCompatible);
                        break;
                    default:
                        throw new InvalidOperationException("Loại tương thích không hợp lệ");
                }
            }
            else
            {
                compatibilitiesQuery = compatibilitiesQuery.Where(bc => bc.IsCompatible);
            }
                // lấy danh sách nhóm máu tương thích với recipient
                var compatibleBloodType = await compatibilitiesQuery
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
            if (!donors.Any()) throw new InvalidOperationException("Không có người có nhóm máu phù hợp hoặc chưa hồi phục");
            var (lat, lng) = await _geocodingService.GetCoordinatesAsync(address);
            if (lat == null || lng == null) throw new InvalidOperationException("Không xác định được toạ độ từ địa chỉ.");
            decimal lng_value = (decimal)lng;
            decimal lat_value = (decimal)lat;
            var result = new List<DonorResultDTO>();
            foreach (var donor in donors)
            {
                var distance = GeoHelper.CalculateDistance(
                    lat_value,
                    lng_value,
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
