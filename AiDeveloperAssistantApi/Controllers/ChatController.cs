using AiDeveloperAssistantApi.Models.DTOs;
using AiDeveloperAssistantApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiDeveloperAssistantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository _chatRepository;

        public ChatController(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send(ChatRequest request)
        {
            var result = await _chatRepository.SendMessageAsync(request);
            return Ok(result);
        }
    }
}
