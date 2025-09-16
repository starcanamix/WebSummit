using Inovatec.WebSummit.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.Models.Response.Auth
{
    public class LoginResponse
    {
        //public string Token { get; set; } = string.Empty;
        public UserViewModel? User { get; set; }
    }
}
