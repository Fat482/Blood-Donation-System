using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface ICommentService
    {
        Task<CommentDTO> AddAsync(CommentCreateDTO dto, int userId);
        Task<List<CommentDTO>> GetByArticleIdAsync(int articleId);
        Task<bool> DeleteAsync(int commentId, int userId, bool isAdmin);
    }

}
