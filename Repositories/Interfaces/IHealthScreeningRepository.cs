using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IHealthScreeningRepository
    {
        Task AddAsync(HealthScreening screening);
        Task SaveChangesAsync();
    }

}
