namespace AiDeveloperAssistantApi.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SessionId { get; set; }

        public string Role { get; set; }
        public string Content { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public ChatSession Session { get; set; }
    }
}
