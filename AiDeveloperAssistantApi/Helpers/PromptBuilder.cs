using AiDeveloperAssistantApi.Models.DTOs;

namespace AiDeveloperAssistantApi.Helpers
{
    public class PromptBuilder
    {
        public static string BuildAgentPrompt(AgentRequest request)
        {
            return $@"
                You are an expert AI Developer Assistant.

                Mode:
                {request.Mode}

                Return only valid JSON. Do not use markdown. Do not wrap response in ```json.

                JSON format:
                {{
                  ""title"": """",
                  ""summary"": """",
                  ""explanation"": """",
                  ""solution"": """",
                  ""generatedCode"": """",
                  ""keyPoints"": [],
                  ""nextSteps"": [],
                  ""score"": 0,
                  ""bugs"": [],
                  ""improvements"": [],
                  ""securityIssues"": [],
                ""diffItems"": [
                    {{
                      ""type"": ""added | removed | changed"",
                      ""originalLine"": """",
                      ""newLine"": """",
                      ""lineNumber"": 0
                    }}
                  ]
                }}

                Rules:
                - Debug Error: find root cause and fix.
                - Understand Topic: explain simply with example.
                - Generate Code: generate clean production-ready code.
                - Improve Code: refactor and improve code.
                - SQL Help: optimize query and suggest indexes.
                - Code Review: find bugs, improvements, security issues, score.
                - Performance Analysis: explain performance issues.
                - Security Review: find security problems.

                Technology:
                {request.Technology}

                Topic:
                {request.Topic}

                Requirement:
                {request.Requirement}

                Error Message:
                {request.ErrorMessage}

                Code:
                {request.Code}
                ";
                        }

                        public static string BuildChatPrompt(List<string> messages, string currentMessage)
                        {
                            return $@"
                You are a helpful AI Developer Assistant.

                Previous conversation:
                {string.Join("\n", messages)}

                User new message:
                {currentMessage}

                Reply clearly and practically for a .NET developer.
                ";
        }
    }
}
