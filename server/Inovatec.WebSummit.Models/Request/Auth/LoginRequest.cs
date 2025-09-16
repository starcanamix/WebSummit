using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.Models.Request.Auth
{
    public class LoginRequest
    {
        [Required, EmailAddress]
        [RegularExpression("^[^@\\s]+@inovatec+\\.(ca)$")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
