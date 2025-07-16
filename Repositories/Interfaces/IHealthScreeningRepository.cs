using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IHealthScreeningRepository
    {
        Task AddAsync(HealthScreening screening);
        Task SaveChangesAsync();
    }

}
