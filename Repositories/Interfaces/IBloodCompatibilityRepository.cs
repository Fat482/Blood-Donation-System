using DuyBranch.Models.DTO;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IBloodCompatibilityRepository
    {
        BloodCompabilityResultDTO GetCompatibleBlood(string bloodType);
    }
}
