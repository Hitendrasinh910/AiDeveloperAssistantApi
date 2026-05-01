using AiDeveloperAssistant.Api.Data;
using AiDeveloperAssistantApi.Helpers;
using AiDeveloperAssistantApi.Models;
using AiDeveloperAssistantApi.Models.DTOs;
using AiDeveloperAssistantApi.Repositories.Interfaces;
using Google.GenAI;
using System;
using System.Text.Json;

namespace AiDeveloperAssistantApi.Repositories.Services
{
    public class AgentRepository : IAgentRepository
    {
        private readonly Client _client;
        private readonly AppDbContext _db;

        public AgentRepository(IConfiguration configuration, AppDbContext db)
        {
            var apiKey = configuration["Gemini:ApiKey"];
            _client = new Client(apiKey: apiKey);
            _db = db;
        }

        public async Task<AgentResponse> ProcessAsync(AgentRequest request)
        {
            try
            {
                var prompt = PromptBuilder.BuildAgentPrompt(request);

                var response = await _client.Models.GenerateContentAsync(
                    model: "gemini-2.5-flash",
                    contents: prompt
                );

                var jsonText = response.Candidates?[0]
                    .Content?.Parts?[0]
                    .Text ?? "{}";

                jsonText = jsonText
                    .Replace("```json", "")
                    .Replace("```", "")
                    .Trim();

                var result = JsonSerializer.Deserialize<AgentResponse>(
                    jsonText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                result ??= new AgentResponse
                {
                    Title = "No response",
                    Summary = "AI returned empty response."
                };

                _db.AgentHistories.Add(new AgentHistory
                {
                    Mode = request.Mode,
                    RequestJson = JsonSerializer.Serialize(request),
                    ResponseJson = JsonSerializer.Serialize(result)
                });

                await _db.SaveChangesAsync();

                return result;
            }
            catch
            {
                return new AgentResponse
                {
                    Title = "AI Model Busy",
                    Summary = "This model is currently experiencing high demand. Spikes in demand are usually temporary. Please try again later.",
                    Solution = "Please retry after some time."
                };
            }
        }
    }
}
