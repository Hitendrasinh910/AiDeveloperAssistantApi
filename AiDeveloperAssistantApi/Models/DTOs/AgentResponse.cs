namespace AiDeveloperAssistantApi.Models.DTOs
{
    public class AgentResponse
    {
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Explanation { get; set; }
        public string Solution { get; set; }
        public string GeneratedCode { get; set; }

        public List<string> KeyPoints { get; set; } = new();
        public List<string> NextSteps { get; set; } = new();

        public int? Score { get; set; }
        public List<string> Bugs { get; set; } = new();
        public List<string> Improvements { get; set; } = new();
        public List<string> SecurityIssues { get; set; } = new();
        public List<DiffItem> DiffItems { get; set; } = new();
    }
}
