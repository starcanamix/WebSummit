using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.InterfacesDAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Asynchronously saves all changes made in the current unit of work to the database.
        /// This method ensures that all tracked entity modifications are persisted.
        /// </summary>
        /// <returns>A task representing the asynchronous save operation.</returns>
        Task SaveChangesAsync();
    }
}