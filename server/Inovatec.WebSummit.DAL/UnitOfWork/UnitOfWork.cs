using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        #region Injected services

        private readonly WebSummitDbContext _context;
        private readonly IUserService _userService;

        #endregion

        #region Repository Storage

        private Dictionary<Type, object>? _repositories;

        #endregion

        protected UnitOfWork(WebSummitDbContext context, IUserService userService)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
            _userService = userService;
        }

        #region IUnitOfWork implementation

        /// <inheritdoc cref="IUnitOfWork.SaveChangesAsync"/>
        public async Task SaveChangesAsync()
        {
            long userId = _userService.GetCurrentUserId();
            if (userId != -1)
            {
                foreach (var entry in _context.ChangeTracker.Entries())
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            if (entry.Metadata.FindProperty("CreatedOn") != null)
                                entry.Property("CreatedOn").CurrentValue = DateTime.UtcNow;
                            if (entry.Metadata.FindProperty("CreatedById") != null)
                                entry.Property("CreatedById").CurrentValue = (long?)userId;

                            break;

                        case EntityState.Modified:
                            if (entry.Metadata.FindProperty("ModifiedOn") != null)
                                entry.Property("ModifiedOn").CurrentValue = DateTime.UtcNow;
                            if (entry.Metadata.FindProperty("ModifiedById") != null)
                                entry.Property("ModifiedById").CurrentValue = (long?)userId;
                            break;
                    }
                }

                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Retrieves an existing instance of the specified DAL type from the internal repository cache,
        /// or initializes a new one if it doesn't exist. The new instance is configured with the current database context.
        /// </summary>
        /// <typeparam name="TDAL">The type of the data access layer to retrieve or initialize.</typeparam>
        /// <returns>An instance of the specified <typeparamref name="TDAL"/>.</returns>
        protected TDAL GetOrInitDAL<TDAL>() where TDAL : BaseDAL, new()
        {
            var type = typeof(TDAL);

            if (_repositories!.ContainsKey(type))
            {
                return (TDAL)_repositories[type];
            }

            var repository = new TDAL();
            repository.SetContext(_context);
            _repositories.Add(type, repository);
            return repository;
        }

        #endregion

        #region IDisposable implementation

        /// <summary>
        /// Releases resources used by the unit of work, including the database context and cached repositories.
        /// </summary>
        public void Dispose()
        {
            _repositories = null;
            _context?.Dispose();
        }
        #endregion
    }
}