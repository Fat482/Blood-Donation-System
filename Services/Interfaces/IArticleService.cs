using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Services.Interfaces
{
    public interface IArticleService
    {
        Task<IEnumerable<ArticleDto>> GetAllAsync();
        Task<ArticleDto?> GetByIdAsync(int id);
        Task<Article> CreateAsync(Article article);
        Task UpdateAsync(int id, ArticleUpdateDto dto);
        Task DeleteAsync(int id);
    }

}
