using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.BL
{
    public class AuthBL : IAuthBL
    {
        private readonly IUnitOfWorkProvider _unitOfWorkProvider;

        public AuthBL(IUnitOfWorkProvider unitOfWorkProvider)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.GetUserByEmail(email);

                if (user == null)
                {
                    return null;
                }

                bool isPasswordValid = password == user.Password ? true : PasswordHelper.Verify(password, user.Password) ? true : false;

                if (!isPasswordValid)
                {
                    return null;
                }

                return user;
            }
        }
    }
}
