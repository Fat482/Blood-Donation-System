using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _service;

        public CommentController(ICommentService service)
        {
            _service = service;
        }

        /// <summary>
        /// Tạo mới một bình luận cho bài viết.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CommentCreateDTO dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _service.AddAsync(dto, userId);
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách bình luận theo ID bài viết.
        /// </summary>
        /// <param name="articleId"></param>
        /// <returns></returns>
        [HttpGet("article/{articleId}")]
        public async Task<IActionResult> GetByArticle(int articleId)
        {
            var result = await _service.GetByArticleIdAsync(articleId);
            return Ok(result);
        }

        /// <summary>
        /// Cập nhật bình luận theo ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var isAdmin = User.IsInRole("Admin") || User.IsInRole("Staff");

            var success = await _service.DeleteAsync(id, userId, isAdmin);
            return success ? Ok("Comment deleted.") : BadRequest("Not allowed to delete this comment.");
        }
    }

}
