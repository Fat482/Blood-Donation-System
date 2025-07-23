using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ArticleRepository : IArticleRepository
{
    private readonly BloodDonationSystemContext _context;

    public ArticleRepository(BloodDonationSystemContext context)
    {
        _context = context;
    }

    public async Task<List<Article>> GetAllAsync()
    {
        return await _context.Articles.Include(a => a.User).ThenInclude(ur => ur.UserRoles).ToListAsync();
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _context.Articles
            .Include(a => a.User).ThenInclude(ur => ur.UserRoles)
            .FirstOrDefaultAsync(a => a.ArticleId == id);
    }

    public async Task<Article> AddAsync(Article article)
    {
        _context.Articles.Add(article);

        await _context.SaveChangesAsync();

        return _context.Articles
            .Include(a => a.User).ThenInclude(ur => ur.UserRoles)
            .FirstOrDefault(a => a.ArticleId == article.ArticleId) ?? article;
    }

    public async Task<bool> UpdateAsync(Article article)
    {
        var existingArticle = await _context.Articles.FindAsync(article.ArticleId);
        if (existingArticle == null || !existingArticle.IsActive)
            return false;

        existingArticle.Title = article.Title;
        existingArticle.Content = article.Content;
        existingArticle.Category = article.Category;
        existingArticle.UpdatedAt = DateTime.UtcNow;
        existingArticle.Status = article.Status;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(int articleId)
    {
        var article = await _context.Articles.FindAsync(articleId);
        if (article == null || article.IsActive == false)
            return false;

        article.IsActive = false;
        _context.Articles.Update(article);
        await _context.SaveChangesAsync();
        return true;
    }

}