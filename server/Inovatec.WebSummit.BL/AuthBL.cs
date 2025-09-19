using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.BL
{
    public class AuthBL : IAuthBL
    {
        #region UnitOfWork services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;

        #endregion

        public AuthBL(IUnitOfWorkProvider unitOfWorkProvider)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
        }

        /// <inheritdoc cref="IAuthBL.LoginAsync" />
        public async Task<User?> LoginAsync(string email, string password)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.GetUserByEmail(email);

                if (user == null)
                {
                    return null;
                }

                bool isPasswordValid = false;
                try
                {
                     isPasswordValid = password == user.Password ? true : PasswordHelper.Verify(password, user.Password) ? true : false;
                }
                catch (BCrypt.Net.SaltParseException ex)
                {
                
                }

                if (!isPasswordValid)
                {
                    return null;
                }

                return user;
            }
        }

    }
}