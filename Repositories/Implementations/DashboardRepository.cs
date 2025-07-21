using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BloodDonationSupportSystem.Repositories.Implementations;

public class DashboardRepository : IDashboardRepository
{
    private readonly BloodDonationSystemContext _ctx;
    public DashboardRepository(BloodDonationSystemContext ctx) => _ctx = ctx;

    /* ---------------- 1. SUMMARY ---------------- */
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startCur = new DateOnly(today.Year, today.Month, 1);
        var startPrev = startCur.AddMonths(-1);

        int totalUnits = await _ctx.BloodUnits.CountAsync(ct);
        int totalDonors = await _ctx.Donors.CountAsync(ct);
        int totalUsers = await _ctx.Users.CountAsync(ct); // 👈 THÊM DÒNG NÀY

        int donationsCur = await _ctx.DonationProcesses
                                      .CountAsync(d => d.DonationDate >= startCur, ct);
        int donationsPrev = await _ctx.DonationProcesses
                                      .CountAsync(d => d.DonationDate >= startPrev && d.DonationDate < startCur, ct);

        var startPrevDt = startPrev.ToDateTime(TimeOnly.MinValue);
        var startCurDt = startCur.ToDateTime(TimeOnly.MinValue);

        int pendingCur = await _ctx.BloodRequests.CountAsync(r => r.Status == "Pending", ct);
        int pendingPrev = await _ctx.BloodRequests
                                    .CountAsync(r => r.Status == "Pending" &&
                                                     r.RequestDate >= startPrevDt &&
                                                     r.RequestDate < startCurDt, ct);

        static decimal MoM(int cur, int prev) => prev == 0 ? 100 : (cur - prev) * 100m / prev;

        return new DashboardSummaryDto(
            TotalBloodUnits: totalUnits,
            ActiveDonors: totalDonors,
            DonationsThisMonth: donationsCur,
            PendingRequests: pendingCur,
            BloodUnitsMoM: 0,
            DonorsMoM: 0,
            DonationsMoM: MoM(donationsCur, donationsPrev),
            RequestsMoM: MoM(pendingCur, pendingPrev),
            TotalUsers: totalUsers); // 👈 TRẢ VỀ
    }


    /* ---------------- 2. INVENTORY ---------------- */
    public Task<List<BloodInventoryDto>> GetInventoryAsync(CancellationToken ct = default)
        => _ctx.BloodInventories
               .Select(i => new BloodInventoryDto(i.BloodType, i.ComponentType, i.UnitsAvailable ?? 0))
               .ToListAsync(ct);

    /* ---------------- 3. MONTHLY TREND ------------ */
    public async Task<List<MonthlyDonationTrendDto>> GetMonthlyTrendAsync(int monthsBack,
                                                                          CancellationToken ct = default)
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-monthsBack));

        var raw = await _ctx.DonationProcesses
    .Where(d => d.DonationDate >= start)                // start là DateOnly
    .GroupBy(d => new { d.DonationDate.Year, d.DonationDate.Month })
    .Select(g => new
    {
        g.Key.Year,
        g.Key.Month,
        Count = g.Count()
    })
    .OrderBy(x => x.Year).ThenBy(x => x.Month)
    .ToListAsync(ct);                                   // <— SQL dừng ở đây

        // ➜ ghép chuỗi tháng/năm & map sang DTO
        var result = raw
            .Select(x => new MonthlyDonationTrendDto(
                $"{x.Month:00}/{x.Year}",
                x.Count))
            .ToList();

        return result;

    }

    /* ---------------- 4. URGENT REQUESTS ---------- */
    public Task<List<EmergencyRequestDto>> GetUrgentRequestsAsync(int take,
                                                                  CancellationToken ct = default)
        => _ctx.BloodRequests
               .Where(r => r.Status == "Pending")
               .OrderByDescending(r => r.EmergencyLevel)
               .ThenByDescending(r => r.RequestDate)
               .Take(take)
               .Select(r => new EmergencyRequestDto(
                   r.BloodType,
                   r.EmergencyLevel,
                   r.Description ?? "N/A",
                   r.RequestDate))
               .ToListAsync(ct);

    /* ---------------- 5. RECENT DONATIONS --------- */
    public Task<List<RecentDonationDto>> GetRecentDonationsAsync(int take,
                                                                 CancellationToken ct = default)
        => _ctx.DonationProcesses
               .Join(_ctx.Donors,           // lấy BloodType
                     dp => dp.DonorId,
                     dn => dn.UserId,
                     (dp, dn) => new { dp, dn })
               .OrderByDescending(t => t.dp.DonationDate)
               .Take(take)
               .Select(t => new RecentDonationDto(
                   t.dp.Donor.FullName,                  // User.FullName
                   t.dn.BloodType,                       // Donor.BloodType
                   t.dp.Volume,
                   t.dp.DonationDate.ToDateTime(TimeOnly.MinValue)))
               .ToListAsync(ct);
}
