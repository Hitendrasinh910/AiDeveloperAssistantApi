using AiDeveloperAssistant.Api.Data;
using AiDeveloperAssistantApi.Models;
using AiDeveloperAssistantApi.Models.DTOs;
using AiDeveloperAssistantApi.Repositories.Interfaces;
using Google.GenAI;
using Microsoft.EntityFrameworkCore;

namespace AiDeveloperAssistantApi.Repositories.Services
{
    public class ChatRepository: IChatRepository
    {
        private readonly AppDbContext _db;
        private readonly Client _client;

        public ChatRepository(AppDbContext db, IConfiguration configuration)
        {
            _db = db;
            _client = new Client(apiKey: configuration["Gemini:ApiKey"]);
        }

        public async Task<ChatResponse> SendMessageAsync(ChatRequest request)
        {
            ChatSession session;

            if (request.SessionId == null || request.SessionId == 0)
            {
                session = new ChatSession
                {
                    Title = request.Message.Length > 40
                        ? request.Message.Substring(0, 40)
                        : request.Message
                };

                _db.ChatSessions.Add(session);
                await _db.SaveChangesAsync();
            }
            else
            {
                session = await _db.ChatSessions
                    .Include(x => x.Messages)
                    .FirstOrDefaultAsync(x => x.Id == request.SessionId.Value);

                if (session == null)
                    throw new Exception("Chat session not found.");
            }

            _db.ChatMessages.Add(new ChatMessage
            {
                SessionId = session.Id,
                Role = "user",
                Content = request.Message
            });

            await _db.SaveChangesAsync();

            var previousMessages = await _db.ChatMessages
                .Where(x => x.SessionId == session.Id)
                .OrderBy(x => x.CreatedOn)
                .Take(20)
                .ToListAsync();

            var conversation = string.Join("\n", previousMessages.Select(x =>
                $"{x.Role}: {x.Content}"
            ));

            var prompt = $@"
                You are an AI Developer Assistant for .NET, Angular, SQL Server and software architecture.

                Conversation so far:
                {conversation}

                Reply practically with code examples if needed.
                ";

            var aiResponse = await _client.Models.GenerateContentAsync(
                model: "gemini-2.5-flash",
                contents: prompt
            );

            var reply = aiResponse.Candidates?[0]
                .Content?.Parts?[0]
                .Text ?? "No response received.";

            _db.ChatMessages.Add(new ChatMessage
            {
                SessionId = session.Id,
                Role = "assistant",
                Content = reply
            });

            await _db.SaveChangesAsync();

            return new ChatResponse
            {
                SessionId = session.Id,
                Reply = reply
            };
        }
    }
}
