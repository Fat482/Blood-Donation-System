using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipientController : ControllerBase
    {
        private readonly IRecipientService _recipientService;
        public RecipientController(IRecipientService recipientService)
        {
            _recipientService = recipientService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterRecipient([FromBody] RecipientRegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                            .Where(e => e.Value.Errors.Count > 0)
                            .Select(e => new {
                                Field = e.Key,
                                Errors = e.Value.Errors.Select(err => err.ErrorMessage).ToList()
                            });
                return BadRequest(ModelState);
            }
            var result = await _recipientService.RegisterRecipientAsync(dto);
            if (result)
            {
                return Ok(new { message = "Recipient registered successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to register recipient. Please try again!!!!" });
            }

        }
    }
}
