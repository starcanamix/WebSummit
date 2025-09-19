using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.Models.Response.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserViewModel? User { get; set; }
    }
}