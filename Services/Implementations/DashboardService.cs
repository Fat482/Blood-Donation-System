using ClosedXML.Excel;                   // <— thêm
using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;     // để dùng ToListAsync / GroupBy async
using System.Text.Json;                  // tuỳ chọn

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly BloodDonationSystemContext _ctx;
        private readonly IDashboardRepository _repo;
        public DashboardService(
         BloodDonationSystemContext ctx,
         IDashboardRepository repo)
        {
            _ctx = ctx;
            _repo = repo;
        }

        public Task<DashboardSummaryDto> GetSummaryAsync() => _repo.GetSummaryAsync();
        public Task<List<BloodInventoryDto>> GetInventoryAsync() => _repo.GetInventoryAsync();
        public Task<List<MonthlyDonationTrendDto>> GetMonthlyTrendAsync(int monthsBack = 6)
            => _repo.GetMonthlyTrendAsync(monthsBack);
        public Task<List<EmergencyRequestDto>> GetUrgentRequestsAsync(int take = 5)
            => _repo.GetUrgentRequestsAsync(take);
        public Task<List<RecentDonationDto>> GetRecentDonationsAsync(int take = 5)
            => _repo.GetRecentDonationsAsync(take);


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
