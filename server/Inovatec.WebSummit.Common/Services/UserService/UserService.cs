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
        
        public string? GetEmail()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;
        }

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

        public string? GetUserFullName()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
        }
        
    }
}