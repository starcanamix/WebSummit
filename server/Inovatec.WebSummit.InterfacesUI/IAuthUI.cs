using Azure.Core;
using Inovatec.WebSummit.Models.Request.Auth;
using Inovatec.WebSummit.Models.Response.Auth;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IAuthUI
    {
        /// <summary>
        /// Authenticates a user based on the provided email and password.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>
        /// A <see cref="ActionResultResponse{LoginResponse}"/> containing user information and a JWT token if authentication is successful.
        /// </returns>
        Task<ActionResultResponse<LoginResponse>> LoginAsync(string email, string password);

        Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request);

        Task<ActionResultResponse<string>> RequestPasswordResetAsync(string email);
        Task<ActionResultResponse<ResetPasswordResponse>> ConfirmPasswordResetAsync(string token, string newPassword);

        Task<ActionResultResponse<bool>> ValidateResetToken(string token);
    }
}