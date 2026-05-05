using AiDeveloperAssistantApi.Models.DTOs;

namespace AiDeveloperAssistantApi.Repositories.Interfaces
{
    public interface IFileAnalyzeRepository
    {
        Task<ProjectFixResponse> AnalyzeProjectAsync(List<IFormFile> files);
    }
}
