using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IJwtService
    {
        Task<BaseLoginResponseDTO?> AuthenticateAsync(LoginDTO loginDTO);
    }
}
