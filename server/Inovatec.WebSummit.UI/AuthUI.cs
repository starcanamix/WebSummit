using AutoMapper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Request.Auth;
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
            return await _authBL.LoginAsync(email, password);
        }

        public async Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = request.Password
            };

            return await _authBL.SignupAsync(user);
        }

        public async Task<ActionResultResponse<string>> RequestPasswordResetAsync(string email)
        {
            return await _authBL.GenerateResetTokenAsync(email);
        }

        public async Task<ActionResultResponse<ResetPasswordResponse>> ConfirmPasswordResetAsync(string token, string newPassword)
        {

            var success = await _authBL.ResetPasswordAsync(token, newPassword);

            if (!success)
            {
                return new ActionResultResponse<ResetPasswordResponse>
                {
                    Success = false,
                    Errors = new List<string> { "Invalid or expired token" }
                };
            }

            return new ActionResultResponse<ResetPasswordResponse>
            {
                Success = true,
                Data = new ResetPasswordResponse
                {
                    Message = "Password has been reset successfully."
                }
            };
        }

        public async Task<ActionResultResponse<bool>> ValidateResetTokenAsync(string token)
        {
           var success =  await _authBL.ValidateResetTokenAsync(token);

            if (!success)
            {
                return new ActionResultResponse<bool>
                {
                    Success = false,
                    Errors = new List<string> { "Invalid or expired token" }
                };
            }

            return new ActionResultResponse<bool>
            {
                Success = true,
                Data = true,
            };
        }

        #endregion
    }
}