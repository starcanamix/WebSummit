using Inovatec.WebSummit.InterfacesUI;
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

    }
}