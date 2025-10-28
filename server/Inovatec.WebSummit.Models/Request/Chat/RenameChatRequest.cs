namespace Inovatec.WebSummit.Models.Request.Chat
{
    public class RenameChatRequest
    {
        public long ChatId { get; set; }
        public string ChatName { get; set; } = $"Group Chat";
    }
}
