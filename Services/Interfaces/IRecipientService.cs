using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IRecipientService
    {
        Task<bool> RegisterRecipientAsync(RecipientRegisterDTO dto);
    }
}
