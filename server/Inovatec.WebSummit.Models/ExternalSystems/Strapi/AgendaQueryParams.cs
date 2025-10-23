namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class AgendaQueryParams
    {
        public string? Search { get; set; }
        public string? Presenter { get; set; }
        public string? SortColumn { get; set; }
        public string? SortMode { get; set; }
        public string? Date { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}