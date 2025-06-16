using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IRecipientService
    {
        Task<bool> RegisterRecipientAsync(RecipientRegisterDTO dto);
        Task<Recipient?> GetRecipientByUserIdAsync(int id);
        Task<List<SearchRecipientDTO>> GetRecipientAsyncByKeyword(string keyword);
    }
}
