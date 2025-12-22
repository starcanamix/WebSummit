namespace Inovatec.WebSummit.Models.ViewModels
{
    public class GetUsersDto
    {
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Role { get; set; } = string.Empty;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool Ascending { get; set; }
        public string? Username { get; set; } = string.Empty;
        public string? Company { get; set; } = string.Empty;
        public string? SortBy { get; set; } = string.Empty;
    }
}