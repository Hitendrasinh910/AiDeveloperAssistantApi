using AiDeveloperAssistantApi.Models.DTOs;
using AiDeveloperAssistantApi.Repositories.Interfaces;
using Google.GenAI;
using System.Text;
using System.Text.Json;

namespace AiDeveloperAssistantApi.Repositories.Services
{
    public class FileAnalyzeRepository : IFileAnalyzeRepository
    {
        private readonly Client _client;

        public FileAnalyzeRepository(IConfiguration configuration)
        {
            _client = new Client(apiKey: configuration["Gemini:ApiKey"]);
        }

        public async Task<ProjectFixResponse> AnalyzeProjectAsync(List<IFormFile> files)
        {
            var allowedExtensions = new[] { ".cs", ".sql", ".json", ".txt", ".log", ".ts", ".html", ".scss" };

            var builder = new StringBuilder();

            foreach (var file in files)
            {
                var ext = Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                    continue;

                using var reader = new StreamReader(file.OpenReadStream());
                var content = await reader.ReadToEndAsync();

                builder.AppendLine($"FILE NAME: {file.FileName}");
                builder.AppendLine("CONTENT:");
                builder.AppendLine(content);
                builder.AppendLine("--------------------------------------------------");
            }

            var prompt = $@"
                    You are a senior software architect and .NET code reviewer.

                    Analyze this uploaded project/files.

                    Return only valid JSON. Do not use markdown.

                    JSON format:
                    {{
                      ""title"": """",
                      ""summary"": """",
                      ""projectIssues"": [],
                      ""architectureIssues"": [],
                      ""securityIssues"": [],
                      ""recommendedFixes"": [],
                      ""refactoredCodeSuggestion"": """",
                      ""score"": 0
                    }}

                    Analyze:
                    - Bugs
                    - Bad architecture
                    - Missing validation
                    - Security problems
                    - Performance problems
                    - Code quality
                    - Recommended fixes

                    Project files:
                    {builder}
                    ";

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

            return JsonSerializer.Deserialize<ProjectFixResponse>(
                jsonText,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new ProjectFixResponse
                {
                    Title = "Unable to analyze project",
                    Summary = "AI response could not be parsed."
                };
        }
    }
}
