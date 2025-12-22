using Azure.Core;
using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.Request.Auth;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class AuthBL : IAuthBL
    {
        #region Declaring Services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IEmailService _emailService;

        #endregion

        public AuthBL(IUnitOfWorkProvider unitOfWorkProvider, IEmailService emailService)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _emailService = emailService;
        }

        #region Implementations

        /// <inheritdoc cref="IAuthBL.LoginAsync" />
        public async Task<ActionResultResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            User? user;

            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                user = await unitOfWork.UserDAL.FindUserByEmailAsync(request.Email);
            }

            if (user == null)
            {
                return new ActionResultResponse<LoginResponse>
                {
                    Success = false,
                    Errors = new List<string>()
                    {
                        "invalidCredentials"
                    }
                };
            }

            if ((ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Pending || (ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Disapproved)
            {
                return new ActionResultResponse<LoginResponse>
                {
                    Success = false,
                    Errors = new List<string>()
                {
                    "accNotApproved"
                }
                };

            }

            bool isPasswordValid = false;

            try
            {
                isPasswordValid = PasswordHelper.Verify(request.Password, user.Password) ? true : false;
            }
            catch (Exception ex)
            {
            }

            if (!isPasswordValid)
            {
                return new ActionResultResponse<LoginResponse>
                {
                    Success = false,
                    Errors = new List<string>()
                    {
                        "invalidCredentials"
                    }
                };
            }

            return new ActionResultResponse<LoginResponse>
            {
                Success = true,
                Data = new LoginResponse
                {
                    Token = JwtTokenHelper.CreateToken(user),
                }
            };
        }

        /// <inheritdoc cref="IAuthBL.SignupAsync(SingupRequest)" />
        public async Task<ActionResultResponse<SignupResponse>> SignupAsync(SignupRequest request)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                bool existingUser = await unitOfWork.UserDAL.EmailExistsAsync(request.Email);
                if (existingUser)
                {
                    return new ActionResultResponse<SignupResponse>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "emailExists"
                        }
                    };
                }

                User user = new()
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Password = PasswordHelper.EncryptPassword(request.Password),
                    CreatedById = 1,
                    CreatedBy = await unitOfWork.UserDAL.GetUserByIdAsync(6),
                    CreatedOn = DateTime.UtcNow,
                    ApprovalStatus = (int)ApprovalStatus.Pending,
                    Company = request.Company,
                    Role = RolesConst.User,
                };

                await unitOfWork.UserDAL.InsertAsync(user);
                await unitOfWork.SaveChangesAsync();

                return new ActionResultResponse<SignupResponse>
                {
                    Success = true,
                    Data = new SignupResponse
                    {
                        Message = "afterReg"
                    }
                };
            }
        }

        /// <inheritdoc cref="IAuthBL.GenerateResetTokenAsync(string)" />
        public async Task<ActionResultResponse<string>> GenerateResetTokenAsync(ForgotPasswordRequest request)
        {
            string token;
            User? user;

            using (var uow = _unitOfWorkProvider.Begin())
            {
                user = await uow.UserDAL.FindUserByEmailAsync(request.Email);
                if (user == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "noUserReg"
                        }
                    };
                }

                token = Guid.NewGuid().ToString();
                user.ResetPasswordToken = token;
                user.ResetPasswordTokenExpiry = DateTime.UtcNow.AddMinutes(5);
                Console.WriteLine(user.ResetPasswordToken);

                await uow.SaveChangesAsync();
            }

            var template = EmailTemplateHelper.LoadTemplate("ResetPasswordTemplate.html");
            var resetLink = $"{ConfigProvider.FrontendUrl}/reset-password?token={token}";

            var body = EmailTemplateHelper.ReplacePlaceholders(template, new Dictionary<string, string>
            {
                { "ResetLink", resetLink }
            });

            await _emailService.SendEmailAsync(user.Email, "Password Reset", body);

            return new ActionResultResponse<string>
            {
                Success = true,
                Data = "passResetMail"
            };
        }

        /// <inheritdoc cref="IAuthBL.ResetPasswordAsync(string, string)" />
        public async Task<ActionResultResponse<string>> ResetPasswordAsync(ResetPasswordRequest request)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByResetTokenAsync(request.Token);
                if (user == null || user.ResetPasswordTokenExpiry < DateTime.UtcNow)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Data = "Invalid reset password token.",
                    };
                }

                user.Password = PasswordHelper.EncryptPassword(request.Password);
                user.ResetPasswordToken = null;
                user.ResetPasswordTokenExpiry = null;

                await uow.SaveChangesAsync();

                return new ActionResultResponse<string>
                {
                    Success = true,
                };
            }
        }

        /// <inheritdoc cref="IAuthBL.ValidateResetTokenAsync(string)" />
        public async Task<ActionResultResponse<string>> ValidateResetTokenAsync(string token)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByResetTokenAsync(token);

                if (user == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Data = "Invalid reset password token.",
                    };
                }

                if (user.ResetPasswordTokenExpiry < DateTime.UtcNow)
                {
                    user.ResetPasswordToken = null;
                    user.ResetPasswordTokenExpiry = null;

                    await uow.SaveChangesAsync();

                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Data = "Reset password token expired.",
                    };
                }

                return new ActionResultResponse<string>
                {
                    Success = true,
                };
            }
        }

        #endregion
    }
}