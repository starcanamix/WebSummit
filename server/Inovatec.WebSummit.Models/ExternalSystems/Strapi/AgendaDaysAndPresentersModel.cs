namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class AgendaDaysAndPresentersModel
    {
        public required DateTime Event_Time_Start { get; set; }
        public required string Presenter { get; set; }
        public bool IsLecture { get; set; }
    }
}