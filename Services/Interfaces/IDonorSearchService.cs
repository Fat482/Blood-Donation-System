using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonorSearchService
    {
        Task<List<DonorResultDTO>> FindMatchingDonorsAsync(int recipientUserId, decimal rangeInKm);

    }
}
