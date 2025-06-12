using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{

    public interface IBloodRequestService
    {
        Task<BloodRequestDTO?> GetBloodRequestByIdAsync(int id);
        Task<IEnumerable<BloodRequestDTO>> GetAllBloodRequestsAsync();
        Task<BloodRequestDTO?> CreateBloodRequestAsync(BloodRequestDTO dto);
        Task<BloodRequestDTO?> CreateBloodRequestForMemberAsync(int id, CreateBloodRequestForMemberDTO dto);
        Task DeleteBloodRequestAsync(int id);
        Task<bool> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto);
    }


}
