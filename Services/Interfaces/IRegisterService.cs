using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IRegisterService
    {
        Task<bool> RegisterUserAsync(UserRegisterDTO dto);
        Task<Recipient?> GetRecipientByUserIdAsync(int id);
    }
}
