using System.ComponentModel.DataAnnotations;

namespace Inovatec.WebSummit.Models.Request.Auth
{
    public class LoginRequest
    {
        [Required, EmailAddress]
        [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}