using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class UserDAL : BaseDAL<User>, IUserDAL
    {
        /// <inheritdoc cref="IUserDAL.GetUserByEmail(string)"/>
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}