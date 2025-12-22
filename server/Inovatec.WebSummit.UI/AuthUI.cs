using AutoMapper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Request.Auth;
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
        public Task<ActionResultResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            return _authBL.LoginAsync(request);
        }

        public Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request)
        {
            return _authBL.SignupAsync(request);
        }

        public Task<ActionResultResponse<string>> RequestPasswordResetAsync(ForgotPasswordRequest request)
        {
            return _authBL.GenerateResetTokenAsync(request);
        }

        public Task<ActionResultResponse<string>> ConfirmPasswordResetAsync(ResetPasswordRequest request)
        {

            return _authBL.ResetPasswordAsync(request);
        }

        public Task<ActionResultResponse<string>> ValidateResetTokenAsync(string token)
        {
            return _authBL.ValidateResetTokenAsync(token);
        }

        #endregion
    }
}