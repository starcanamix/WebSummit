using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class IntakeUnitOfWork : UnitOfWork, IIntakeUnitOfWork
    {
        public IntakeUnitOfWork(WebSummitDbContext context, IUserService userService) : base(context, userService)
        {
        }

        public IUserDAL UserDAL => GetOrInitDAL<UserDAL>();
    }
}
