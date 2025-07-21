using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repository;

        public CommentService(ICommentRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommentDTO> AddAsync(CommentCreateDTO dto, int userId)
        {
            var comment = new Comment
            {
                ArticleId = dto.ArticleId,
                Content = dto.Content,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _repository.AddAsync(comment);

            return new CommentDTO
            {
                CommentId = result.CommentId,
                ArticleId = result.ArticleId,
                UserId = result.UserId,
                UserFullName = result.User.FullName,
                Content = result.Content,
                CreatedAt = result.CreatedAt
            };
        }

        public async Task<List<CommentDTO>> GetByArticleIdAsync(int articleId)
        {
            var comments = await _repository.GetByArticleIdAsync(articleId);
            return comments.Select(c => new CommentDTO
            {
                CommentId = c.CommentId,
                ArticleId = c.ArticleId,
                UserId = c.UserId,
                UserFullName = c.User.FullName,
                Content = c.Content,
                CreatedAt = c.CreatedAt
            }).ToList();
        }

        public async Task<bool> DeleteAsync(int commentId, int userId, bool isAdmin)
        {
            var comment = await _repository.GetByIdAsync(commentId);
            if (comment == null || !comment.IsActive)
                return false;
            
            if (!isAdmin)
            {
                if (comment.UserId != userId || !comment.IsActive)
                    return false;
            }

            return await _repository.DeleteAsync(comment);
        }
    }

}
