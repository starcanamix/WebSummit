using Inovatec.WebSummit.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IUserDAL
    {
        Task<User?> GetUserByEmail(string email);
    }
}
