namespace Inovatec.WebSummit.Models.Request.Chat
{
    public class CreateChatRequest
    {
        public string? ChatName { get; set; }
        public long? AdminId { get; set; }
        public long CreatorId { get; set; }
        public List<long> UserIds { get; set; } = new();
        public string Company { get; set; } = string.Empty;
    }
}
