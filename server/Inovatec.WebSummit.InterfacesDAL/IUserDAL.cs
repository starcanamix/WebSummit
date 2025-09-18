using Inovatec.WebSummit.Models.Entity;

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
    }
}