using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IBloodRequestRepository
    {
        public Task<BloodRequest?> GetBloodRequestByIdAsync(int id);

        public Task<List<BloodRequest>> GetAllBloodRequestsAsync();

        public Task<BloodRequest?> CreateBloodRequestAsync(BloodRequest bloodRequest);
        Task<BloodRequest> CreateBloodRequestForMember(int recipientId, int quantity);
        Task DeleteBloodRequestAsync(int id);
        Task UpdateBloodRequestAsync(int id, BloodRequest request);
   
    }
}
