using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Shared;
using System.Security.Claims;


namespace Inovatec.WebSummit.Common.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /*
        public string? GetEmail()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.Email);

        }

        public int GetCurrentUserId()
        {
            if (_httpContextAccessor.HttpContext != null)
            {
                var id = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (id != null)
                    return int.Parse(id);
            }

            return -1;
        }

        public string? GetUserFullName()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
        }
        */
    }
}
