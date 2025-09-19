using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class UnitOfWorkProvider : IUnitOfWorkProvider
    {
        #region Injected services

        private IServiceProvider _serviceProvider;

        #endregion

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