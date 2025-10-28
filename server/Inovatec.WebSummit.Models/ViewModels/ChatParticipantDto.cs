namespace Inovatec.WebSummit.Models.ViewModels
{
    public class ChatParticipantDto
    {
        public long ChatId { get; set; }

        public long UserId { get; set; }

        public int UnreadMessagesCount { get; set; }
    }
}
