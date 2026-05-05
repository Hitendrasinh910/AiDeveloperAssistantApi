using AiDeveloperAssistantApi.Models.DTOs;

namespace AiDeveloperAssistantApi.Repositories.Interfaces
{
    public interface IChatRepository
    {
        Task<ChatResponse> SendMessageAsync(ChatRequest request);

    }
}
