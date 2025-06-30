using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{

    public interface IBloodRequestService
    {
        Task<BloodRequestDTO?> GetBloodRequestByIdAsync(int id);
        Task<List<BloodRequestDTO>> GetAllBloodRequestsAsync();
        Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto);
        Task<bool> CancelBloodRequestAsync(int id); 
        Task<bool> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto);
        Task<bool> ApproveBloodRequestAsync(int requestId, int staffId, string note);

    }


}
