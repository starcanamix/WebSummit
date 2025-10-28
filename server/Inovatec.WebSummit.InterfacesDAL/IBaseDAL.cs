using System.Linq.Expressions;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IBaseDAL<T> : IDisposable where T : class
    {
        /// <summary>
        /// Finds all items asynchronously.
        /// </summary>
        /// <returns>A task representing the list of items.</returns>
        Task<List<T>> FindAllAsync();

        /// <summary>
        /// Finds an item by its ID asynchronously.
        /// </summary>
        /// <param name="id">The ID of the item to find.</param>
        /// <returns>A task representing the found item if it exists; otherwise, null.</returns>
        Task<T?> FindByIdAsync(long id);

        /// <summary>
        /// Finds items asynchronously based on a list of IDs.
        /// </summary>
        /// <param name="ids">The list of IDs to search for.</param>
        /// <returns>A task representing the list of found items.</returns>
        Task<List<T>> FindItemsByListOfIdsAsync(List<long> ids);

        /// <summary>
        /// Finds items asynchronously based on specific properties.
        /// </summary>
        /// <param name="filter">The filter expression for selecting items.</param>
        /// <returns>A task representing the list of found items.</returns>
        Task<List<T>> FindAllBySpecificPropertiesAsync(Expression<Func<T, bool>> filter);

        /// <summary>
        /// Inserts an item asynchronously.
        /// </summary>
        /// <param name="item">The item to insert.</param>
        /// <returns>A task representing the result of the operation.</returns>
        Task InsertAsync(T item);

        /// <summary>
        /// Inserts multiple items asynchronously.
        /// </summary>
        /// <param name="items">The list of items to insert.</param>
        /// <returns>A task representing the result of the operation.</returns>
        Task InsertMultipleItemsAsync(List<T> items);

        /// <summary>
        /// Updates an item.
        /// </summary>
        /// <param name="item">The item to update.</param>
        void Update(T item);

        /// <summary>
        /// Updates specific properties of an entity.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <param name="modifiedProperties">The properties to modify.</param>
        void UpdateSpecificProperties(T entity, params Expression<Func<T, object>>[] modifiedProperties);

        /// <summary>
        /// Deletes an item asynchronously by its ID.
        /// </summary>
        /// <param name="id">The ID of the item to delete.</param>
        Task DeleteAsync(long id);

        /// <summary>
        /// Deletes an item asynchronously.
        /// </summary>
        /// <param name="entity">The item to delete.</param>
        Task DeleteAsync(T? entity);
    }
}