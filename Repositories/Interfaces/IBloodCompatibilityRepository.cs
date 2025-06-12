using DuyBranch.Models.DTO;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IBloodCompatibilityRepository
    {
        BloodCompatibilityResultDTO GetCompatibleBlood(string bloodType);
    }
}
