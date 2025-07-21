using BloodDonationSupportSystem.Models.DTO;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IDonorSearchService
    {
        Task<List<DonorResultDTO>> FindMatchingDonorsAsync(int recipientUserId, decimal rangeInKm, string address, ClaimsPrincipal User, string? inputBloodType = null);

    }
}
