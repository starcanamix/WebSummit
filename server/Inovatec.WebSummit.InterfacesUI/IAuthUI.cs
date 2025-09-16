using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inovatec.WebSummit.Models.Response.Auth;


namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IAuthUI
    {
        Task<Models.ViewModels.Response<LoginResponse>> LoginAsync(string email, string password);
    }
}
