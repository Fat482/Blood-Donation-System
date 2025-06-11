using DuyBranch.Models.DTO;

namespace DuyBranch.Services.Interfaces
{
    public interface IJwtService
    {
        Task<LoginResponseDTO?> AuthenticateAsync(LoginDTO loginDTO);
    }
}
