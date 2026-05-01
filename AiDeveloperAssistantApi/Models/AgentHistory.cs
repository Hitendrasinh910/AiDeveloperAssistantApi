namespace AiDeveloperAssistantApi.Models
{
    public class AgentHistory
    {
        public int Id { get; set; }
        public string Mode { get; set; }
        public string RequestJson { get; set; }
        public string ResponseJson { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
