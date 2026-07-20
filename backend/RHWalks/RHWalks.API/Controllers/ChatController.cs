using Microsoft.AspNetCore.Mvc;
using RHWalks.API.Models.DTO;
using RHWalks.API.Services;

namespace RHWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService chatService;

        public ChatController(IChatService chatService)
        {
            this.chatService = chatService;
        }

        // POST /api/chat — public : les visiteurs peuvent poser des questions
        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
                return BadRequest(new { message = "Le message ne peut pas être vide." });

            var reply = await chatService.GetReplyAsync(request.Message);
            return Ok(new ChatResponseDto { Reply = reply });
        }
    }
}