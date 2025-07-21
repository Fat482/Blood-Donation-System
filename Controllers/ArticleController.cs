using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Services.Implementations;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class ArticleController : ControllerBase
{
    private readonly IArticleService _articleService;

    public ArticleController(IArticleService articleService)
    {
        _articleService = articleService;
    }

    /// <summary>
    /// Lấy danh sách tất cả các bài viết.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        bool isStaff = User.Identity?.IsAuthenticated == true &&
                   (User.IsInRole("Staff") || User.IsInRole("Admin"));

        var articles = await _articleService.GetAllAsync(isStaff);
        return Ok(articles);
    }


    /// <summary>
    /// Lấy bài viết theo ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        bool isStaff = User.Identity?.IsAuthenticated == true &&
                  (User.IsInRole("Staff") || User.IsInRole("Admin"));

        var article = await _articleService.GetByIdAsync(id, isStaff);
        if (article == null)
            return NotFound("Article not found or not available.");

        return Ok(article);
    }

    /// <summary>
    /// Lấy tất cả các bài viết đang chờ phê duyệt.
    /// </summary>
    /// <returns></returns>
    [HttpGet("pending")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> GetAllPending()
    {
        bool isStaff = User.Identity?.IsAuthenticated == true &&
                   (User.IsInRole("Staff") || User.IsInRole("Admin"));

        var pendingArticles = await _articleService.GetAllPendingAsync(isStaff);
        return Ok(pendingArticles);
    }


    /// <summary>
    /// Tạo mới một bài viết.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateArticleDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized("You must be logged in to create an article.");

        var role = User.IsInRole("Staff") ? "Staff" : "Member"; // hoặc lấy role từ claim
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        if (role == null)
            return Unauthorized("You must be logged in to create an article.");

        var created = await _articleService.CreateAsync(dto, role, userId);

        return CreatedAtAction(nameof(GetById), new { id = created.ArticleId }, created);
    }

    /// <summary>
    /// Câp nhật một bài viết theo ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> UpdateArticle(int id, [FromBody] UpdateArticleDTO dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var isStaff = User.IsInRole("Staff") || User.IsInRole("Admin");
          
        var updated = await _articleService.UpdateAsync(id, dto);

        if (!updated)
            return BadRequest("You are not authorized to update this article or the article does not exist.");

        return Ok("Article updated successfully.");
    }

    /// <summary>
    /// Phê duyệt hoặc từ chối một bài viết theo ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="status"></param>
    /// <returns></returns>
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Approve(int id, [FromQuery] string status)
    {
        var staffId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        status = status.Trim();

        if (status != "Approved" && status != "Rejected")
            return BadRequest("Status must be either 'Approved' or 'Rejected'.");

        var success = await _articleService.ApproveOrRejectAsync(id, status.ToString(), staffId);
        if (!success)
            return NotFound();

        return Ok("The article status has been updated successfully.");
    }

    /// <summary>
    /// Xóa một bài viết theo ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isStaff = User.Identity?.IsAuthenticated == true &&
                   (User.IsInRole("Staff") || User.IsInRole("Admin"));

        var article = await _articleService.GetByIdAsync(id, isStaff);
        if (article == null)
            return NotFound();

        await _articleService.DeleteAsync(id);
        return Ok("Article deleted successfully.");
    }
}