namespace Inovatec.WebSummit.Models.Request.Chat
{
    public class SendMessageRequest
    {
        public long SenderId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
