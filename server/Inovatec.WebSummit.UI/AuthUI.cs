using Azure;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Response.Auth;
using Inovatec.WebSummit.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Inovatec.WebSummit.UI
{
    public class AuthUI : IAuthUI
    {
        private readonly IAuthBL _authBL;
        //private readonly IMapper _mapper;

        public AuthUI(IAuthBL authBL/*, IMapper mapper*/)
        {
            _authBL = authBL;
            //_mapper = mapper;
        }

        public async Task<Models.ViewModels.Response<LoginResponse>> LoginAsync(string email, string password)
        {
            var user = await _authBL.LoginAsync(email, password);

            if (user == null)
            {
                return new Models.ViewModels.Response<LoginResponse>
                {
                    Success = false,
                    Errors = new List<string>()
                    {
                        "Invalid credentials"
                    }
                };
            }

            return new Models.ViewModels.Response<LoginResponse>
            {
                Success = true,
                Data = new LoginResponse
                {
                    //Token = TokenHelper.CreateToken(user),
                    //User = _mapper.Map<UserViewModel>(user)
                    User = new UserViewModel { Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, Id = user.Id }
                }
            };
        }
    }
}
