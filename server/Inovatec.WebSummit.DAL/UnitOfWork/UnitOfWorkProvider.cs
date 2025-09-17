using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class UnitOfWorkProvider : IUnitOfWorkProvider
    {
        private IServiceProvider _serviceProvider;

        public UnitOfWorkProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IWebSummitUnitOfWork Begin()
        {
            return (IWebSummitUnitOfWork)_serviceProvider.GetService(typeof(IWebSummitUnitOfWork));
        }
    }
}
