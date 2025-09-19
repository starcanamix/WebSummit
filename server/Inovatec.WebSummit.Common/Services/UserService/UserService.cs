using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Inovatec.WebSummit.Common.Services.UserService
{
    public class UserService : IUserService
    {
        #region Injected services

        private readonly IHttpContextAccessor _httpContextAccessor;

        #endregion

        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc cref="IUserService.GetEmail"/>
        public string? GetEmail()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;
        }

        /// <inheritdoc cref="IUserService.GetCurrentUserId"
        public int GetCurrentUserId()
        {
            if (_httpContextAccessor.HttpContext != null)
            {
                var id = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (id != null)
                    return int.Parse(id);
            }

            return -1;
        }

        /// <inheritdoc cref="IUserService.GetUserFullName"/>
        public string? GetUserFullName()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
        }
    }
}