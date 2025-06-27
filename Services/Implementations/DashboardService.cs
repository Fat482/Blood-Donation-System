using ClosedXML.Excel;                   // <— thêm
using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.EntityFrameworkCore;     // để dùng ToListAsync / GroupBy async
using System.Text.Json;                  // tuỳ chọn

namespace DuyBranch.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly BloodDonationSystemContext _ctx;

        public DashboardService(BloodDonationSystemContext ctx) => _ctx = ctx;

        /* 1️⃣ Thống kê số lượt hiến máu theo tháng */
        public async Task<IEnumerable<DonationSummaryDTO>> GetDonationsByMonthAsync(int year)
        {
            // Lấy dữ liệu thô từ DB trước
            var raw = await _ctx.DonationProcesses
                .Where(d => d.DonationDate.Year == year)
                .ToListAsync(); // chuyển sang LINQ in-memory

            // Sau đó group và format trên bộ nhớ
            var result = raw
                .GroupBy(d => new { d.DonationDate.Year, d.DonationDate.Month })
                .Select(g => new DonationSummaryDTO
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    TotalDonations = g.Count()
                })
                .OrderBy(d => d.Period)
                .ToList();

            return result;
        }



        public async Task<IEnumerable<InventoryItemDTO>> GetInventoryByAreaAsync(string? area)
        {
            var raw = await (from b in _ctx.BloodUnits
                             where b.Status == "Available"
                             join u in _ctx.Users on b.DonorId equals u.UserId
                             select new
                             {
                                 u.Address,
                                 b.BloodType,
                                 b.ComponentType
                             }).ToListAsync(); // chuyển sang truy vấn in-memory

            // Nếu có filter khu vực thì lọc bằng C# sau khi ToList
            if (!string.IsNullOrWhiteSpace(area))
            {
                raw = raw.Where(x =>
                    !string.IsNullOrEmpty(x.Address) &&
                    x.Address.Contains(area, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return raw
                .GroupBy(x => new { x.Address, x.BloodType, x.ComponentType })
                .Select(g => new InventoryItemDTO
                {
                    Address = g.Key.Address ?? "Unknown",
                    BloodType = g.Key.BloodType,
                    ComponentType = g.Key.ComponentType,
                    Units = g.Count()
                })
                .OrderBy(i => i.Address)
                .ThenBy(i => i.BloodType)
                .ToList();
        }


        /* 3️⃣ Xuất Excel các lượt hiến máu trong khoảng thời gian */
        public async Task<byte[]> ExportDonationsExcelAsync(DateOnly from, DateOnly to)
        {
            var list = await _ctx.DonationProcesses
                .Where(d => d.DonationDate >= from && d.DonationDate <= to)
                .Select(d => new
                {
                    d.DonationId,
                    d.DonationDate,
                    d.DonorId,
                    d.Volume,
                    d.StaffId
                })
                .OrderBy(d => d.DonationDate)
                .ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Donations");
            ws.Cell(1, 1).InsertTable(list);            // ClosedXML auto-table

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();                         // Controller sẽ trả File(...) cho client
        }
    }
}
