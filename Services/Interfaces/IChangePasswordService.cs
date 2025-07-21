using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IChangePasswordService
    {
        Task SendResetCodeAsync(ChangePasswordRequestDTO dto);
        Task<bool> VerifyCodeAsync(VerifyResetCodeDTO dto);
        Task ResetPasswordAsync(ResetPasswordDTO dto);
        Task ChangePasswordWithCurrentAsync(ChangePasswordWithCurrentDTO dto);

    }
}
