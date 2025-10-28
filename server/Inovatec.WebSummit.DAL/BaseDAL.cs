using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Inovatec.WebSummit.DAL
{
    public class BaseDAL<T> : BaseDAL, IBaseDAL<T> where T : class
    {
        protected DbSet<T> _dbSet { get; private set; }

        /// <summary>
        /// Sets the database context and initializes the DbSet for the specified entity type.
        /// This method is called once to avoid reinitialization.
        /// </summary>
        /// <param name="context">The database context to be used for data operations.</param>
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

        /// <summary>
        /// Releases the database context and any resources used by the DAL.
        /// </summary>
        public void Dispose()
        {
            _context?.Dispose();
        }

        #endregion

        #region Find

        /// <inheritdoc cref="IBaseDAL{T}.FindAllAsync"/>
        public virtual async Task<List<T>> FindAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        /// <inheritdoc cref="IBaseDAL{T}.FindByIdAsync(long)"/>
        public virtual async Task<T?> FindByIdAsync(long id)
        {
            return await _dbSet.FindAsync(id);
        }

        /// <inheritdoc cref="IBaseDAL{T}.FindItemsByListOfIdsAsync(List{long})"/>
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

        /// <inheritdoc cref="IBaseDAL{T}.FindAllBySpecificPropertiesAsync(Expression{Func{T, bool}})"/>
        public virtual async Task<List<T>> FindAllBySpecificPropertiesAsync(Expression<Func<T, bool>> filter)
        {
            return await _dbSet.Where(filter).ToListAsync();
        }

        #endregion

        #region Insert

        /// <inheritdoc cref="IBaseDAL{T}.InsertAsync(T)"/>
        public virtual async Task InsertAsync(T item)
        {
            await _dbSet.AddAsync(item);
        }

        /// <inheritdoc cref="IBaseDAL{T}.InsertMultipleItemsAsync(List{T})"/>
        public virtual async Task InsertMultipleItemsAsync(List<T> items)
        {
            await _dbSet.AddRangeAsync(items);
        }

        #endregion

        #region Update

        /// <inheritdoc cref="IBaseDAL{T}.Update(T)"/>
        public virtual void Update(T item)
        {
            _dbSet.Update(item);
        }

        /// <inheritdoc cref="IBaseDAL{T}.UpdateSpecificProperties(T, Expression{Func{T, object}}[])"/>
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

        /// <inheritdoc cref="IBaseDAL{T}.DeleteAsync(long)"/>
        public virtual async Task DeleteAsync(long id)
        {
            var entity = await FindByIdAsync(id);
            await DeleteAsync(entity);
        }

        public virtual async Task DeleteAsync(T? entity)
        {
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