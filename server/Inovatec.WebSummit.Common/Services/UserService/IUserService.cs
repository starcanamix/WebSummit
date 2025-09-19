namespace Inovatec.WebSummit.Common.Services.UserService
{
    public interface IUserService
    {
        // <summary>
        /// Retrieves the unique identifier of the currently authenticated user.
        /// </summary>
        /// <returns>The ID of the current user.</returns>
        int GetCurrentUserId();

        /// <summary>
        /// Gets the full name of the currently authenticated user.
        /// </summary>
        /// <returns>The user's full name, or <c>null</c> if not available.</returns>
        string? GetUserFullName();

        /// <summary>
        /// Retrieves the email address of the currently authenticated user.
        /// </summary>
        /// <returns>The user's email address, or <c>null</c> if not available.</returns
        string? GetEmail();
    }
}