using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IUserRepository
    {

        Task<Donor?> GetDonorByEmailAsync(string email);
        Task<Recipient?> GetRecipientByEmailAsync(string email);
        Task<Staff?> GetStaffByEmailAsync(string email);

    }
}
