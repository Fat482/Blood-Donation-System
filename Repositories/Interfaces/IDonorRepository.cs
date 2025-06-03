using DuyBranch.Models.Entities;
using System.Threading.Tasks;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IDonorRepository
    {
        Task<Donor?> GetDonorByIdAsync(int id); // Get donor by ID
        Task<Donor?> GetDonorByEmailAsync(string email); // Get donor by email
        Task AddAsync(Donor donor); // Add a new donor
        Task<bool> SaveChangesAsync(); // Save changes to the database
    }
}
