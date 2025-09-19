namespace Inovatec.WebSummit.InterfacesDAL.UnitOfWork
{
    public interface IUnitOfWorkProvider
    {

        /// <summary>
        /// Begins a new unit of work, providing a transactional context for database operations.
        /// Use this method to group multiple operations into a single transaction.
        /// </summary>
        /// <returns>An instance of <see cref="IWebSummitUnitOfWork"/> representing the new unit of work.</returns>
        IWebSummitUnitOfWork Begin();
    }
}