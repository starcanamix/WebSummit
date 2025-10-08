using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Response.Auth;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IAuthBL
    {
        /// <summary>
        /// Authenticates a user based on provided email and password.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>
        /// A <see cref="User"/> object if the credentials are valid; otherwise, <c>null</c>.
        /// </returns>
        Task<ActionResultResponse<LoginResponse>> LoginAsync(string email, string password);
        Task<ActionResultResponse<SignupResponse>> SignupAsync(User user);
        Task<ActionResultResponse<string>> GenerateResetTokenAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        Task<bool> ValidateResetTokenAsync(string token);
    }
}