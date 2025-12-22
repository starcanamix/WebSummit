using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class LectureFeedback
    {
        public int Id { get; set; }
        public required string DocumentId { get; set; }
        public required int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public required DateTime CreatedAt { get; set; }
        public required DateTime UpdatedAt { get; set; }
        public required AgendaModel Agenda { get; set; } = null!;
        public required long User_Id { get; set; }
        public UserDto? User { get; set; }
    }
}