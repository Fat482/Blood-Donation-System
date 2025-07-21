using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
        Task<List<BloodInventoryDto>> GetInventoryAsync(CancellationToken ct = default);
        Task<List<MonthlyDonationTrendDto>> GetMonthlyTrendAsync(int monthsBack, CancellationToken ct = default);
        Task<List<EmergencyRequestDto>> GetUrgentRequestsAsync(int take, CancellationToken ct = default);
        Task<List<RecentDonationDto>> GetRecentDonationsAsync(int take, CancellationToken ct = default);
    }
}
