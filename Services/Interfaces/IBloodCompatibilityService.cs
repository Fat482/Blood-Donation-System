using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IBloodCompatibilityService
    {
        BloodCompabilityResultDTO GetBloodCompatibility(string bloodType);
    }
}
