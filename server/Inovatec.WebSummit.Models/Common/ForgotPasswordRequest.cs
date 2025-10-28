using System.ComponentModel.DataAnnotations;

namespace Inovatec.WebSummit.Models.Common
{
    public class ForgotPasswordRequest
    {
        [Required, EmailAddress]
        [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
        public string Email { get; set; } = string.Empty;
    }
}