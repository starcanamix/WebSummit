using Inovatec.WebSummit.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IAuthBL
    {
        Task<User?> LoginAsync(string email, string password);
    }
}
