using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IUserDAL: IBaseDAL<User>
    {
        /// <summary>
        /// Retrieves a user entity from the database based on the provided email address.
        /// </summary>
        /// <param name="email">The email address of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="User"/> entity if found; otherwise, <c>null</c>.</returns>
        Task<User?> GetUserByEmail(string email);

        /// <summary>
        /// Retrieves a user entity from the database based on the provided id.
        /// </summary>
        /// <param name="email">The id of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="User"/> entity if found; otherwise, <c>null</c>.</returns>
        Task<User?> GetUserById(long id);

        /// <summary>
        /// Retrieves a user profile from the database by user ID, including profile picture data if available.
        /// </summary>
        /// <param name="id">The ID of the user whose profile is being retrieved.</param>
        Task<User?> GetUserProfile(int id);
    }
}