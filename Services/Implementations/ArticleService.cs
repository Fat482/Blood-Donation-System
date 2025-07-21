using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _articleRepository;
        public ArticleService(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }
        public async Task<List<ArticleDTO>> GetAllAsync(bool isStaff)
        {
            var articles = await _articleRepository.GetAllAsync();

            if (!isStaff)
            {
                articles = articles
                    .Where(a => a.Status == "Approved" && a.IsActive)
                    .ToList();
            }

            return articles.Select(articles => new ArticleDTO
            {
                ArticleId = articles.ArticleId,
                Title = articles.Title,
                Content = articles.Content,
                UserId = articles.UserId,
                CreatedAt = articles.CreatedAt,
                UpdatedAt = articles.UpdatedAt,
                Category = articles.Category,
                UserFullName = articles.User?.FullName ?? "",
                Status =articles.Status,
                Role = articles.User?.UserRoles?.FirstOrDefault()?.Role ?? "Member"
            }).ToList();
        }
        public async Task<ArticleDTO?> GetByIdAsync(int id, bool isStaff)
        {
            var article = await _articleRepository.GetByIdAsync(id);

            if (!isStaff && (!article.IsActive || article.Status != "Approved"))
                return null;

            return new ArticleDTO
            {

                ArticleId = article.ArticleId,
                Title = article.Title,
                Content = article.Content,
                UserId = article.UserId,
                CreatedAt = article.CreatedAt,
                UpdatedAt = article.UpdatedAt,
                Category = article.Category,
                UserFullName = article.User?.FullName ?? "",
                Status = article.Status,
                Role = article.User?.UserRoles?.FirstOrDefault()?.Role ?? "Member"
            };
        }
        public async Task<ArticleDTO> CreateAsync(CreateArticleDTO dto, string role, int userId)
        {
            var article = new Article
            {
                Title = dto.Title,
                Content = dto.Content,
                UserId = userId, // Lấy UserId từ token
                Category = dto.Category,
                CreatedAt = DateTime.UtcNow,
                Status = role == "Staff" ? "Approved" : "Pending", // Nếu là Staff thì duyệt luôn, nếu Member thì để Pending
                IsActive = true
            };

            var createdArticle = await _articleRepository.AddAsync(article);

            return new ArticleDTO
            {
                ArticleId = createdArticle.ArticleId,
                Title = createdArticle.Title,
                Content = createdArticle.Content,
                UserId = createdArticle.UserId,
                CreatedAt = createdArticle.CreatedAt,
                UpdatedAt = createdArticle.UpdatedAt,
                Category = createdArticle.Category,
                UserFullName = createdArticle.User?.FullName ?? "",
                Status = createdArticle.Status,
                Role = role
            };
        }
        public async Task<bool> UpdateAsync(int id, UpdateArticleDTO dto)
        {
            var article = await _articleRepository.GetByIdAsync(id);

            if (article == null || !article.IsActive)
                return false;

            article.Title = dto.Title;
            article.Content = dto.Content;
            article.Category = dto.Category;
            article.UpdatedAt = DateTime.UtcNow;

            return await _articleRepository.UpdateAsync(article);
        }
        public async Task<bool> DeleteAsync(int articleId)
        {
            return await _articleRepository.DeleteAsync(articleId);
        }
        public async Task<bool> ApproveOrRejectAsync(int articleId, string status, int staffId)
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null || !article.IsActive)
                return false;

            if (status !="Approved" && status != "Rejected")
            {
                return false;
            }

            article.Status = status;
            article.UpdatedAt = DateTime.UtcNow;
            article.ApprovedBy = staffId;

            await _articleRepository.UpdateAsync(article);
            return true;
        }
        public async Task<Article?> GetEntityByIdAsync(int id)
        {
            return await _articleRepository.GetByIdAsync(id);
        }
        public async Task<List<ArticleDTO>> GetAllPendingAsync(bool isStaff)
        {
            var articles = await _articleRepository.GetAllAsync();
            
            if (isStaff)
            {
                articles = articles
                    .Where(a => a.Status == "Pending" && a.IsActive)
                    .ToList();
            }
            return articles.Select(articles => new ArticleDTO
            {
                ArticleId = articles.ArticleId,
                Title = articles.Title,
                Content = articles.Content,
                UserId = articles.UserId,
                CreatedAt = articles.CreatedAt,
                UpdatedAt = articles.UpdatedAt,
                Category = articles.Category,
                UserFullName = articles.User?.FullName ?? "",
                Status = articles.Status,
                Role = articles.User?.UserRoles?.FirstOrDefault()?.Role ?? "Member"
            }).ToList();
        }
    }
}
