namespace BloodDonationSupportSystem.Models.DTO
{
    public record DashboardSummaryDto(
     int TotalBloodUnits,
     int ActiveDonors,
     int DonationsThisMonth,
     int PendingRequests,
     decimal BloodUnitsMoM,        // % thay đổi so với tháng trước
     decimal DonorsMoM,
     decimal DonationsMoM,
     decimal RequestsMoM,
        int TotalUsers);

    // DTOs/BloodInventoryDto.cs
    public record BloodInventoryDto(string BloodType, string Component, int UnitsAvailable);

    // DTOs/MonthlyDonationTrendDto.cs
    public record MonthlyDonationTrendDto(string Month, int Count);

    // DTOs/EmergencyRequestDto.cs
    public record EmergencyRequestDto(
        string BloodType,
        string EmergencyLevel,
        string Hospital,
        DateTime RequestDateTime);

    // DTOs/RecentDonationDto.cs
    public record RecentDonationDto(
        string DonorName,
        string BloodType,
        int VolumeMl,
        DateTime DonationDate);
}
