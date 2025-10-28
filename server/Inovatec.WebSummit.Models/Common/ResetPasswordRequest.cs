using System.ComponentModel.DataAnnotations;

namespace Inovatec.WebSummit.Models.Request.Auth
{
    public class ResetPasswordRequest
    {
        public string Token { get; set; } = string.Empty;
        
        [Required]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$")]
        public string Password { get; set; } = string.Empty;

    }
}