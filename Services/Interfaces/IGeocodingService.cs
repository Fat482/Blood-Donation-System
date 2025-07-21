namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IGeocodingService
    {
        Task<(double? lat, double? lng)> GetCoordinatesAsync(string address);
    }
}
