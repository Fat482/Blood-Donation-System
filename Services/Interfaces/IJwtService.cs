using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IJwtService
    {
        Task<BaseLoginResponseDTO?> AuthenticateAsync(LoginDTO loginDTO);
    }
}
