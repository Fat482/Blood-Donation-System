
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IArticleRepository
    {
        Task<List<Article>> GetAllAsync();
        Task<Article?> GetByIdAsync(int id);
        Task<Article> AddAsync(Article article);
        Task<bool> UpdateAsync(Article article);
        Task<bool> DeleteAsync(int articleId);

    }
}
