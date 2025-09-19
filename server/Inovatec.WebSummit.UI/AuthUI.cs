using AutoMapper;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Response.Auth;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class AuthUI : IAuthUI
    {
        #region Injected services

        private readonly IAuthBL _authBL;
        private readonly IMapper _mapper;

        #endregion

        public AuthUI(IAuthBL authBL, IMapper mapper)
        {
            _authBL = authBL;
            _mapper = mapper;
        }

        #region Implementation of IAuthUI

        ///<inheritdoc cref="IAuthUI.LoginAsync">
        public async Task<ActionResultResponse<LoginResponse>> LoginAsync(string email, string password)
        {
            var user = await _authBL.LoginAsync(email, password);

            if (user == null)
            {
                return new ActionResultResponse<LoginResponse>
                {
                    Success = false,
                    Errors = new List<string>()
                    {
                        "Invalid credentials"
                    }
                };
            }

            return new ActionResultResponse<LoginResponse>
            {
                Success = true,
                Data = new LoginResponse
                {
                    Token = TokenHelper.CreateToken(user),
                    User = _mapper.Map<UserViewModel>(user)
                }
            };
        }

        #endregion
    }
}