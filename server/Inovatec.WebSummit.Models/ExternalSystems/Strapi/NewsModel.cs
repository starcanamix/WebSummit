namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class NewsModel
    {
        public int Id { get; set; }
        public required string DocumentId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime PublishTime { get; set; }
        public PictureModel? Picture { get; set; }
    }
}
