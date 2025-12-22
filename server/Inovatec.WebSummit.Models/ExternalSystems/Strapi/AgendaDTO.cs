namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class AgendaDTO
    {
        public string DocumentId { get; set; }
        public List<long> Participants { get; set; } = new();
        public required DateTime Event_Time_End { get; set; }
        public bool IsLecture { get; set; }
    }
}