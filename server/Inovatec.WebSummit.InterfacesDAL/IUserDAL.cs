using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IUserDAL : IBaseDAL<User>
    {
        /// <summary>
        /// Retrieves a user entity from the database based on the provided email address.
        /// </summary>
        /// <param name="email">The email address of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="User"/> entity if found; otherwise, <c>null</c>.</returns>
        Task<User?> FindUserByEmailAsync(string email);

        /// <summary>
        /// Checks whether a user with the specified email address exists in the database.
        /// </summary>
        /// <param name="email">The email address to check.</param>
        /// <returns>True if the user exists; otherwise, false.</returns>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>
        /// Retrieves a user associated with the given password reset token.
        /// </summary>
        /// <param name="token">The reset token used to identify the user.</param>
        /// <returns>The user if found; otherwise, null.</returns>
        Task<User?> GetUserByResetTokenAsync(string token);

        /// <summary>
        /// Retrieves a paginated list of users with optional filtering and sorting.
        /// </summary>
        /// <param name="firstName">Optional filter by first name.</param>
        /// <param name="lastName">Optional filter by last name.</param>
        /// <param name="email">Optional filter by email address.</param>
        /// <param name="role">Optional filter by user role.</param>
        /// <param name="pageIndex">The index of the page to retrieve (starting from 1).</param>
        /// <param name="pageSize">The number of users per page.</param>
        /// <param name="sortBy">The field to sort by (e.g., "name", "createdAt").</param>
        /// <param name="ascending">Specifies whether sorting should be in ascending order.</param>
        /// <returns>A paginated result containing the list of users and the total count.</returns>
        Task<PaginationResult<User>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending, string? username, string? company);
        /// <summary>
        /// Retrieves a user entity from the database based on the provided id.
        /// </summary>
        /// <param name="email">The id of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="User"/> entity if found; otherwise, <c>null</c>.</returns>
        Task<User?> GetUserByIdAsync(long id);

        /// <summary>
        /// Retrieves a user profile from the database by user ID, including profile picture data if available.
        /// </summary>
        /// <param name="id">The ID of the user whose profile is being retrieved.</param>
        Task<User?> GetUserProfileAsync(int id);

        Task<List<User>> GetUsersByIdsAsync(List<long> userIds);

        Task<List<User>> GetUsersByCompanyNameAsync(string companyName);

        Task<List<string>> GetCompaniesAsync(string company);
    }
}