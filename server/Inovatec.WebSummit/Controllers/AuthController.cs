using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Request.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/auth/")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region UI services

        private readonly IAuthUI _authUI;

        #endregion

        public AuthController(IAuthUI authUI)
        {
            _authUI = authUI;
        }

        /// <summary>
        /// Authenticates a user using the provided email and password.
        /// </summary>
        /// <param name="loginRequest">The login request containing the user's email and password.</param>
        /// <returns>
        /// A <see cref="LoginResponse"/> object containing user information and a JWT token if authentication is successful; otherwise, an error response.
        /// </returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            return Ok(await _authUI.LoginAsync(loginRequest.Email, loginRequest.Password));
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest signupRequest)
        {
            return Ok(await _authUI.SignupAsync(signupRequest));
        }

        [HttpPost("request-reset")]
        public async Task<IActionResult> RequestReset([FromBody] ForgotPasswordRequest request)
        {
            return Ok(await _authUI.RequestPasswordResetAsync(request.Email));
        }

        [HttpPost("confirm-reset")]
        public async Task<IActionResult> ConfirmReset([FromBody] ResetPasswordRequest request)
        {
            return Ok(await _authUI.ConfirmPasswordResetAsync(request.Token, request.Password));
        }

        [HttpGet("validate-reset-token")]
        public async Task<IActionResult> ValidateResetToken([FromQuery] string token)
        {
            return Ok(await _authUI.ValidateResetTokenAsync(token));
        }
    }
}