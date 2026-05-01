using AiDeveloperAssistantApi.Models.DTOs;

namespace AiDeveloperAssistantApi.Repositories.Interfaces
{
    public interface IAgentRepository
    {
        Task<AgentResponse> ProcessAsync(AgentRequest request);
    }
}
