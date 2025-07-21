namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface ILogoutService
    {
        Task InvalidateTokenAsync(string token);
        Task<bool> IsTokenInvalidatedAsync(string token);
    }
}
