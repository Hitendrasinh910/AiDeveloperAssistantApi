namespace AiDeveloperAssistantApi.Models.DTOs
{
    public class ProjectFixResponse
    {
        public string Title { get; set; }
        public string Summary { get; set; }
        public List<string> ProjectIssues { get; set; } = new();
        public List<string> ArchitectureIssues { get; set; } = new();
        public List<string> SecurityIssues { get; set; } = new();
        public List<string> RecommendedFixes { get; set; } = new();
        public string RefactoredCodeSuggestion { get; set; }
        public int Score { get; set; }
    }
}
