using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IBloodCompatibilityRepository
    {
        BloodCompatibilityResultDTO GetCompatibleBlood(string bloodType);
    }
}
