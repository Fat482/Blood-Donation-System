using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class LogoutService : ILogoutService
    {
        private readonly IMemoryCache _cache;

        public LogoutService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task InvalidateTokenAsync(string token)
        {
            _cache.Set(token, true, TimeSpan.FromHours(1)); 
            return Task.CompletedTask;
        }

        public Task<bool> IsTokenInvalidatedAsync(string token)
        {
            return Task.FromResult(_cache.TryGetValue(token, out _));
        }
    }

}
