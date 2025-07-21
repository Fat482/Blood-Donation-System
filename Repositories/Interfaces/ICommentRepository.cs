using BloodDonationSupportSystem.Models.Entities;
namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        Task<Comment> AddAsync(Comment comment);
        Task<List<Comment>> GetByArticleIdAsync(int articleId);
        Task<Comment?> GetByIdAsync(int commentId);
        Task<bool> DeleteAsync(Comment comment);
    }

}
