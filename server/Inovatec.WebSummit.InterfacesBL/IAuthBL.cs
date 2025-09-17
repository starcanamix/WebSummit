using Inovatec.WebSummit.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        Task<User?> LoginAsync(string email, string password);
    }
}