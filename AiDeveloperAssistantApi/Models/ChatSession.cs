using Microsoft.Extensions.AI;

namespace AiDeveloperAssistantApi.Models
{
    public class ChatSession
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public List<ChatMessage> Messages { get; set; } = new();
    }
}
