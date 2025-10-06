namespace Inovatec.WebSummit.Models.ViewModels
{
    public class PaginationResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Count { get; set; }

    }
}
