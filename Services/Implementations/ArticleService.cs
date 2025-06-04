
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
namespace DuyBranch.Services.Implementations
{

    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _repository;

        public ArticleService(IArticleRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ArticleDto>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ArticleDto?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task<Article> CreateAsync(Article article) => _repository.AddAsync(article);
        public async Task UpdateAsync(int id, ArticleUpdateDto dto)
        {
            var article = await _repository.GetByIdAsync(id); // ✅ dùng id từ URL
            if (article == null) return;

            article.Title = dto.Title;
            article.Content = dto.Content;
            article.Category = dto.Category;
            article.StaffId = dto.StaffId;
            article.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(id, dto);
        }


        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);


    }
}
