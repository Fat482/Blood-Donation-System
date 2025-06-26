using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<IEnumerable<DonationSummaryDTO>> GetDonationsByMonthAsync(int year);
        Task<IEnumerable<InventoryItemDTO>> GetInventoryByAreaAsync(string? area);
        Task<byte[]> ExportDonationsExcelAsync(DateOnly from, DateOnly to);
    }
}
