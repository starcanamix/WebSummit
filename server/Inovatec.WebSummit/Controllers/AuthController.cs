using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Request.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/auth/")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthUI _authUI;

        public AuthController(IAuthUI authUI)
        {
            _authUI = authUI;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            return Ok(await _authUI.LoginAsync(loginRequest.Email, loginRequest.Password));
        }
    }
}
