using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
      public interface IAuthService
    {
        Task<AuthResultDTO> LoginAsync(LoginDTO loginDTO);
    }
}
