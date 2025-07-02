using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ArticleRepository : IArticleRepository
{
    private readonly BloodDonationSystemContext _context;

    public ArticleRepository(BloodDonationSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ArticleDto>> GetAllAsync()
    {
        return await _context.Articles
            .Include(a => a.User)
            .Select(a => new ArticleDto
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Content = a.Content,
                UserId = a.UserId,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                Category = a.Category,
                UserFullName = a.User.FullName
            })
            .ToListAsync();
    }

    public async Task<ArticleDto?> GetByIdAsync(int id)
    {
        return await _context.Articles
            .Where(a => a.ArticleId == id)
            .Select(a => new ArticleDto
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Content = a.Content,
                UserId = a.UserId,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                Category = a.Category,
                UserFullName = a.User != null ? a.User.FullName : ""
            })
            .FirstOrDefaultAsync();
    }


    public async Task<Article> AddAsync(Article article)
    {
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();
        return article;
    }

    public async Task UpdateAsync(int id, ArticleUpdateDto dto)
    {
        var article = await _context.Articles.FindAsync(id);

        if (article == null)
            throw new InvalidOperationException("Không tìm thấy bài viết");

        article.Title = dto.Title;
        article.Content = dto.Content;
        article.Category = dto.Category;
        article.UserId = dto.UserId;
        article.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }



    public async Task DeleteAsync(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article != null)
        {
            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<Article?> GetEntityByIdAsync(int id)
    {
        return await _context.Articles.FindAsync(id); // Hoặc Include(...) nếu cần
    }


}