using AiDeveloperAssistantApi.Models.DTOs;
using AiDeveloperAssistantApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiDeveloperAssistantApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IAgentRepository _agentRepository;

        public AgentController(IAgentRepository agentRepository)
        {
            _agentRepository = agentRepository;
        }

        [HttpPost("process")]
        public async Task<IActionResult> Process(AgentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Mode))
                return BadRequest("Mode is required.");

            var result = await _agentRepository.ProcessAsync(request);
            return Ok(result);
        }
    }
}
