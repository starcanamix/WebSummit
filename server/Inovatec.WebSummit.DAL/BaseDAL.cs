using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Inovatec.WebSummit.DAL
{
    public class BaseDAL<T> : BaseDAL, IBaseDAL<T> where T : class
    {
        protected DbSet<T> _dbSet { get; private set; }

        public override void SetContext(WebSummitDbContext context)
        {
            if (_isSetContextIsExecuted)
            {
                return;
            }

            base.SetContext(context);
            _dbSet = context.Set<T>();
        }

        #region Implementation of IDisposable

        public void Dispose()
        {
            _context?.Dispose();
        }

        #endregion

        #region Find

        public virtual async Task<List<T>> FindAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<T?> FindByIdAsync(long id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<List<T>> FindItemsByListOfIdsAsync(List<long> ids)
        {
            ParameterExpression entityParametar = Expression.Parameter(typeof(T), "x");
            MemberExpression idProperty = Expression.Property(entityParametar, "Id");
            ConstantExpression idListConstant = Expression.Constant(ids);
            MethodCallExpression containsMethod = Expression.Call(idListConstant, typeof(List<long>).GetMethod("Contains"), idProperty);

            IQueryable<T> query = _dbSet;
            return await query
                .Where(Expression.Lambda<Func<T, bool>>(containsMethod, entityParametar))
                .ToListAsync();
        }

        public virtual async Task<List<T>> FindAllBySpecificPropertiesAsync(Expression<Func<T, bool>> filter)
        {
            return await _dbSet.Where(filter).ToListAsync();
        }

        #endregion

        #region Insert

        public virtual async Task InsertAsync(T item)
        {
            await _dbSet.AddAsync(item);
        }

        public virtual async Task InsertMultipleItemsAsync(List<T> items)
        {
            await _dbSet.AddRangeAsync(items);
        }

        #endregion

        #region Update

        public virtual void Update(T item)
        {
            _dbSet.Update(item);
        }

        public virtual void UpdateSpecificProperties(T entity, params Expression<Func<T, object>>[] modifiedProperties)
        {
            _context.Attach(entity);
            foreach (var property in modifiedProperties)
            {
                _context.Entry(entity).Property(property).IsModified = true;
            }
        }

        #endregion

        #region Delete

        public virtual async Task DeleteAsync(long id)
        {
            var entity = await FindByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }
        #endregion
    }

    public class BaseDAL
    {
        protected WebSummitDbContext _context { get; private set; }

        protected bool _isSetContextIsExecuted = false;

        public virtual void SetContext(WebSummitDbContext context)
        {
            _context = context;
            _isSetContextIsExecuted = true;
        }
    }
}
