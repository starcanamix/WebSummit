namespace Inovatec.WebSummit.Models.ViewModels
{
    public class ChatDto
    {

        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsGroup { get; set; }
        public bool IsCompany { get; set; } = false;
        public long? AdminId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public MessageDto? LastMessage { get; set; }
        public List<UserDto> Users { get; set; }
        public int NewMessagesCount { get; set; }
        public List<ChatParticipantDto> Participants { get; set; }
    }
}
