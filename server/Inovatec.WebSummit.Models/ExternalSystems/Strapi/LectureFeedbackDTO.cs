namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class LectureFeedbackDTO
    {
        public int rating { get; set; }
        public string comment { get; set; } = string.Empty;
        public string agenda { get; set; } = string.Empty;
        public long user_id { get; set; }
    }
}