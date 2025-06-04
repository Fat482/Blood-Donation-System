using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ArticleController : ControllerBase
{
    private readonly IArticleService _context;

    public ArticleController(IArticleService context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var articles = await _context.GetAllAsync();
        return Ok(articles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var article = await _context.GetByIdAsync(id);
        return article == null ? NotFound() : Ok(article);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateArticleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var article = new Article
        {
            Title = dto.Title,
            Content = dto.Content,
            StaffId = dto.StaffId,
            Category = dto.Category,
            CreatedAt = DateTime.UtcNow

        };

        var created = await _context.CreateAsync(article);

        return CreatedAtAction(nameof(GetById), new { id = created.ArticleId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateArticle(int id, [FromBody] ArticleUpdateDto dto)
    {
        var article = await _context.GetByIdAsync(id);

        if (article == null)
            return NotFound();

        // Gán dữ liệu mới
        article.Title = dto.Title;
        article.Content = dto.Content;
        article.Category = dto.Category;
        article.StaffId = dto.StaffId;
        article.UpdatedAt = DateTime.UtcNow;

        await _context.UpdateAsync(id, dto);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await _context.GetByIdAsync(id);
        if (article == null)
            return NotFound();

        await _context.DeleteAsync(id);
        return NoContent();
    }


}