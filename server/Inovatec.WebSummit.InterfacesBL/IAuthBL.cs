using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Request.Auth;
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
        Task<ActionResultResponse<LoginResponse>> LoginAsync(LoginRequest request);

        Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request);

        /// <summary>
        /// Generates a password reset token for the user with the specified email.
        /// Stores the token and expiry time, and sends a reset link via email.
        /// </summary>
        /// <param name="email">The email address of the user requesting a password reset.</param>
        /// <returns>An ActionResultResponse containing a success message or error if the user is not found.</returns>
        Task<ActionResultResponse<string>> GenerateResetTokenAsync(ForgotPasswordRequest request);

        /// <summary>
        /// Resets the user's password using a valid reset token.
        /// Encrypts the new password and clears the reset token and expiry.
        /// </summary>
        /// <param name="token">The reset token used to identify the user.</param>
        /// <param name="newPassword">The new password to be set.</param>
        /// <returns>True if the password was successfully reset; otherwise, false.</returns>
        Task<ActionResultResponse<string>> ResetPasswordAsync(ResetPasswordRequest request);

        /// <summary>
        /// Validates whether a password reset token is still valid and unused.
        /// If invalid, clears the token and expiry from the user's record.
        /// </summary>
        /// <param name="token">The reset token to validate.</param>
        /// <returns>True if the token is valid; otherwise, false.</returns>
        Task<ActionResultResponse<string>> ValidateResetTokenAsync(string token);
    }
}