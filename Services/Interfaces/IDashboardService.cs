using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();
        Task<List<BloodInventoryDto>> GetInventoryAsync();
        Task<List<MonthlyDonationTrendDto>> GetMonthlyTrendAsync(int monthsBack = 6);
        Task<List<EmergencyRequestDto>> GetUrgentRequestsAsync(int take = 5);
        Task<List<RecentDonationDto>> GetRecentDonationsAsync(int take = 5);
        Task<byte[]> ExportDonationsExcelAsync(DateOnly from, DateOnly to);
    }
}
