using System.ComponentModel.DataAnnotations;

namespace Inovatec.WebSummit.Models.Common
{
    public class ForgotPasswordRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}