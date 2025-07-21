using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{

    public interface IBloodRequestService
    {
        Task<BloodRequestDTO?> GetBloodRequestByIdAsync(int id);
        Task<List<BloodRequestDTO>> GetAllBloodRequestsAsync(int userId, string role);
        Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto, int staffId);
        Task<bool> CancelBloodRequestAsync(int id); 
        Task<BloodRequestDTO> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto);
        //Task<bool> ApproveBloodRequestAsync(int requestId, int staffId, string status, string note);
        Task<(bool Success, string Message)> ApproveBloodRequestAsync(int requestId, int staffId, string status, string note);
        Task<BloodRequestDTO?> CreateEmergencyBloodRequestAsync(CreateEmergencyBloodRequestDTO dto, int staffId);
        Task<List<BloodRequestDTO>> GetPendingRequestsSortedAsync();

    }
}
