using BloodDonationSupportSystem.Models.DTO;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IDonorSearchService
    {
        Task<List<DonorResultDTO>> FindMatchingDonorsAsync(decimal rangeInKm, string address, string? inputBloodType = null, string? compatibilityFilter = null);

    }
}
