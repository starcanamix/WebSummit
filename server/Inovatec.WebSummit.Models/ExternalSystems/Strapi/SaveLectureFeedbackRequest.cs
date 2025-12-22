namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class SaveLectureFeedbackRequest
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string AgendaId { get; set; } = null!;
        public long UserId { get; set; }
    }
}