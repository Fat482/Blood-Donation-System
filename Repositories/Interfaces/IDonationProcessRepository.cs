using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IDonationProcessRepository
    {
        Task AddAsync(DonationProcess donation);
    }

}
