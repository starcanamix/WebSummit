namespace Inovatec.WebSummit.Models.ViewModels
{
    public class AgendaModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime Event_Time_Start { get; set; }
        public required DateTime Event_Time_End { get; set; }
        public required string Presenter { get; set; }
        public required List<ParticipantModel> Participants { get; set; }
    }
}