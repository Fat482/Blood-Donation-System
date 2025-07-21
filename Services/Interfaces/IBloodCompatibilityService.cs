using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IBloodCompatibilityService
    {
        BloodCompatibilityResultDTO GetBloodCompatibility(string bloodType);
    }
}
