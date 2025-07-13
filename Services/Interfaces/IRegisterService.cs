using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IRegisterService
    {
        Task<bool> RegisterUserAsync(UserRegisterDTO dto);
        Task<Recipient?> GetRecipientByUserIdAsync(int id);
        Task<List<SearchRecipientDTO>> GetRecipientAsyncByKeyword(string keyword);
    }
}
