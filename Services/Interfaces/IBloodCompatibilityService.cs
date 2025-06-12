using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IBloodCompatibilityService
    {
        BloodCompatibilityResultDTO GetBloodCompatibility(string bloodType);
    }
}
