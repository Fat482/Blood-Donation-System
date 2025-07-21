using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class CommentRepository : ICommentRepository
    {
        private readonly BloodDonationSystemContext _context;

        public CommentRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<Comment> AddAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return await _context.Comments.Include(c => c.User).FirstAsync(c => c.CommentId == comment.CommentId);
        }

        public async Task<List<Comment>> GetByArticleIdAsync(int articleId)
        {
            return await _context.Comments
                .Include(c => c.User)
                .Where(c => c.ArticleId == articleId && c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int commentId)
        {
            return await _context.Comments.Include(c => c.User).FirstOrDefaultAsync(c => c.CommentId == commentId);
        }

        public async Task<bool> DeleteAsync(Comment comment)
        {
            comment.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
