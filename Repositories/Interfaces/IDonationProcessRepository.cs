using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IDonationProcessRepository
    {
        Task AddAsync(DonationProcess donation);
    }

}
