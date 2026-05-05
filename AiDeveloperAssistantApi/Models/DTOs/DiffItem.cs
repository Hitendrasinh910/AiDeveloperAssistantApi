namespace AiDeveloperAssistantApi.Models.DTOs
{
    public class DiffItem
    {
        public string Type { get; set; }
        public string OriginalLine { get; set; }
        public string NewLine { get; set; }
        public int LineNumber { get; set; }
    }
}
