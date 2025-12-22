using System.Text.Json.Serialization;

namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class AgendaModel
    {
        public int Id { get; set; }
        public required string DocumentId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime Event_Time_Start { get; set; }
        public required DateTime Event_Time_End { get; set; }
        public required string Presenter { get; set; }
        public required List<ParticipantModel> Participants { get; set; }
        public string? About_Presenter { get; set; }
        public PictureModel? Picture { get; set; }
        public bool IsLecture { get; set; }

        public List<LectureFeedback> Lecture_Feedbacks { get; set; } = new();
        public double? AverageRating { get; set; }
    }

    public class PictureModel
    {
        public string? Url { get; set; }
    }
}