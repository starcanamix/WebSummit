using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WebSummitDbContext _context;
        private Dictionary<Type, object>? _repositories;
        private readonly IUserService _userService;

        protected UnitOfWork(WebSummitDbContext context, IUserService userService)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
            _userService = userService;
        }

        #region IUnitOfWork implementation

        public async Task SaveChangesAsync()
        {
            int userId = _userService.GetCurrentUserId();
            foreach (var entry in _context.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Property("CreatedOn").CurrentValue = DateTime.Now;
                        entry.Property("CreatedById").CurrentValue = userId;

                        break;

                    case EntityState.Modified:
                        entry.Property("ModifiedOn").CurrentValue = DateTime.Now;
                        entry.Property("ModifiedById").CurrentValue = userId;

                        break;
                }
            }

            await _context.SaveChangesAsync();
        }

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

        public void Dispose()
        {
            _repositories = null;
            _context?.Dispose();
        }
        #endregion
    }
}
