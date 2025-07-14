using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IRecipientService
    {
        Task<bool> RegisterRecipientAsync(RecipientRegisterDTO dto);
        Task<List<RecipientDTO>> GetRecipientAsyncByKeyword(string keyword);
        Task<List<RecipientDTO>> GetAllRecipientsAsync();
        Task<List<RecipientDTO>> GetAllRecipientsIsActiveAsync();
    }
}
