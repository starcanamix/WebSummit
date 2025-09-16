using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.DAL
{
    internal class UserDAL : BaseDAL<User>, IUserDAL
    {
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _dbSet.SingleOrDefaultAsync(x => x.Email == email);
        }
    }
}
