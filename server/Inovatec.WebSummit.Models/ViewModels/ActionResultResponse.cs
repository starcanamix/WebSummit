namespace Inovatec.WebSummit.Models.ViewModels
{
    public class ActionResultResponse<T>
    {
        public T? Data { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}