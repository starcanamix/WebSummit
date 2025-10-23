namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class AgendaUpdateParticipantRequest
    {
        public AgendaUpdateData data { get; set; } = new AgendaUpdateData();
    }

    public class AgendaUpdateData
    {
        public List<ParticipantConnect> participants { get; set; } = new List<ParticipantConnect>();
    }

    public class ParticipantConnect
    {
        public int user_id { get; set; }
    }
}