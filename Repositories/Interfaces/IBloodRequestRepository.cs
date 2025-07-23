using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IBloodRequestRepository
    {
        public Task<BloodRequest?> GetBloodRequestByIdAsync(int id);

        public Task<List<BloodRequest>> GetAllBloodRequestsAsync();

        public Task<BloodRequest?> CreateBloodRequestAsync(BloodRequest bloodRequest);
        Task CancelBloodRequestAsync(int id);
        Task UpdateBloodRequestAsync(int id, BloodRequest request);
        Task<User?> CreateUserAsync(User user);
        Task<List<BloodRequest>> GetPendingRequestsAsync();


    }
}
