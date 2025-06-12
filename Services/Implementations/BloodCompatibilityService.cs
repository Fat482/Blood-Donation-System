using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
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
