using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IRecipientService
    {
        Task<List<RecipientDTO>> GetAllRecipientsAsync();
        Task<List<RecipientDTO>> GetAllRecipientsIsActiveAsync();
        Task<RecipientDTO?> GetRecipientByUserIdAsync(int id);
        Task<List<RecipientDTO>> GetRecipientAsyncByKeyword(string keyword);
    }
}
