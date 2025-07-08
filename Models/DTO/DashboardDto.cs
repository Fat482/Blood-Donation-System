namespace DuyBranch.Models.DTO
{
    public record CountTileDto(string Title, int Value, double Percent);
    public record BloodInventoryItemDto(string BloodType, int Units, DateOnly NearestExpiry);
    public record MonthlyDonationDto(string Month, int Count);
    public record EmergencyRequestDto(string BloodType, string Level, string Hospital, DateTime RequestedAt);
    public record RecentDonationDto(string DonorName, string BloodType, int Volume, DateOnly Date);

    public class DashboardDto
    {
        public required CountTileDto TotalBloodUnits { get; init; }
        public required CountTileDto ActiveDonors { get; init; }
        public required CountTileDto MonthlyDonations { get; init; }
        public required CountTileDto PendingRequests { get; init; }
        public required CountTileDto TotalUsers { get; init; }

        public required IReadOnlyList<BloodInventoryItemDto> InventoryByType { get; init; }
        public required IReadOnlyList<MonthlyDonationDto> DonationTrend { get; init; }
        public required IReadOnlyList<EmergencyRequestDto> EmergencyList { get; init; }
        public required IReadOnlyList<RecentDonationDto> RecentDonations { get; init; }
    }
}
