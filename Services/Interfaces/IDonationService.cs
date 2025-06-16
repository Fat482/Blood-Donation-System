using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IDonationService
    {
        Task<DonationEligibilityDTO> GetDonationEligibilityAsync(int userId);
    }
}
