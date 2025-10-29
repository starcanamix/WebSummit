using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.Models.ViewModels
{
    public class AddNotificationDto
    {
        public long UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public int? NotificationType { get; set; }
        public bool IsRead { get; set; }
        public DateTime RecievedAt { get; set; }
        public long? ChatId { get; set; }
    }
}