using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.InterfacesDAL.UnitOfWork
{
    public interface IWebSummitUnitOfWork : IUnitOfWork
    {
        IUserDAL UserDAL { get; }
    }
}
