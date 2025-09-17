using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class UnitOfWorkProvider : IUnitOfWorkProvider
    {
        private IServiceProvider _serviceProvider;

        public UnitOfWorkProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc cref="IUnitOfWorkProvider.Begin"/>
        public IWebSummitUnitOfWork Begin()
        {
            return (IWebSummitUnitOfWork)_serviceProvider.GetService(typeof(IWebSummitUnitOfWork));
        }
    }
}