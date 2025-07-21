using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class BloodCompatibilityService : IBloodCompatibilityService
    {
        private readonly IBloodCompatibilityRepository _repository;
        public BloodCompatibilityService(IBloodCompatibilityRepository repository)
        {
            _repository = repository;
        }

        public BloodCompatibilityResultDTO GetBloodCompatibility(string bloodType)
        {
            if (string.IsNullOrWhiteSpace(bloodType))
            {
                return null;
            }
            return _repository.GetCompatibleBlood(bloodType);
        }
    }
}
