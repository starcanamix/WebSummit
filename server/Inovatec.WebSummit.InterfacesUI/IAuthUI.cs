using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Request.Auth;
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
        Task<ActionResultResponse<LoginResponse>> LoginAsync(LoginRequest request);
        Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request);
        Task<ActionResultResponse<string>> RequestPasswordResetAsync(ForgotPasswordRequest request);
        Task<ActionResultResponse<string>> ConfirmPasswordResetAsync(ResetPasswordRequest request);
        Task<ActionResultResponse<string>> ValidateResetTokenAsync(string token);
    }
}