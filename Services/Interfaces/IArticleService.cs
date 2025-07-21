using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IArticleService
    {
        Task<List<ArticleDTO>> GetAllAsync(bool isStaff);
        Task<List<ArticleDTO>> GetAllPendingAsync(bool isStaff);
        Task<ArticleDTO?> GetByIdAsync(int id, bool isStaff);
        Task<ArticleDTO> CreateAsync(CreateArticleDTO dto, string role, int userId);
        Task<bool> UpdateAsync(int id, UpdateArticleDTO dto);
        Task <bool> DeleteAsync(int articleId);
        Task<bool> ApproveOrRejectAsync(int articleId, string status, int staffId);
        Task<Article?> GetEntityByIdAsync(int id);
    }

}
