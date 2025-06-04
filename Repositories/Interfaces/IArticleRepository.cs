
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Repositories.Interfaces
{
    public interface IArticleRepository
    {
        Task<IEnumerable<ArticleDto>> GetAllAsync();
        Task<ArticleDto?> GetByIdAsync(int id);
        Task<Article> AddAsync(Article article);
        Task UpdateAsync(int id, ArticleUpdateDto dto);
        Task DeleteAsync(int id);
        Task<Article?> GetEntityByIdAsync(int id); // 👈 thêm mới

    }
}
