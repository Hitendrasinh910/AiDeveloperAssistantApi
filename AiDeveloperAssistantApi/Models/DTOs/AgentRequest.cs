namespace AiDeveloperAssistantApi.Models.DTOs
{
    public class AgentRequest
    {
        public string Mode { get; set; }
        public string Technology { get; set; }
        public string Topic { get; set; }
        public string Requirement { get; set; }
        public string ErrorMessage { get; set; }
        public string Code { get; set; }
    }
}
