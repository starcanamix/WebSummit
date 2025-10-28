using Azure.Core;
using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Common;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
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
        public async Task<ActionResultResponse<LoginResponse>> LoginAsync(string email, string password)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.FindUserByEmailAsync(email);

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

                if((ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Pending || (ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Disapproved)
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
                    isPasswordValid = PasswordHelper.Verify(password, user.Password) ? true : false;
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
                    CreatedById = 6,
                    CreatedBy = await unitOfWork.UserDAL.GetUserByIdAsync(6),
                    CreatedOn = DateTime.UtcNow,
                    ApprovalStatus = (int)ApprovalStatus.Pending,
                    Company = request.Company,
                };

                await unitOfWork.UserDAL.InsertAsync(user);
                await unitOfWork.SaveChangesAsync();

                var insertedUser = await unitOfWork.UserDAL.FindUserByEmailAsync(user.Email);
                if(insertedUser == null)
                {
                    return new ActionResultResponse<SignupResponse>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "failedToAdd"
                        }
                    };
                }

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
        public async Task<ActionResultResponse<string>> GenerateResetTokenAsync(string email)
        {
            using(var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.FindUserByEmailAsync(email);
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
               
                var token = Guid.NewGuid().ToString();
                user.ResetPasswordToken = token;
                user.ResetPasswordTokenExpiry = DateTime.UtcNow.AddMinutes(5);
                user.ResetPasswordTokenUsed = false;
                Console.WriteLine(user.ResetPasswordToken);

                await uow.SaveChangesAsync();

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
        }

        /// <inheritdoc cref="IAuthBL.ResetPasswordAsync(string, string)" />
        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByResetTokenAsync(token);
                if(user == null || user.ResetPasswordTokenExpiry < DateTime.UtcNow) return false;

                user.Password = PasswordHelper.EncryptPassword(newPassword);
                user.ResetPasswordToken = null;
                user.ResetPasswordTokenExpiry = null;

                await uow.SaveChangesAsync();
                return true;
            }
        }

        /// <inheritdoc cref="IAuthBL.ValidateResetTokenAsync(string)" />
        public async Task<bool> ValidateResetTokenAsync(string token)
        {
            using(var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByResetTokenAsync(token);

                if (user == null)
                    return false;

                if (user.ResetPasswordTokenExpiry < DateTime.UtcNow)
                {
                    user.ResetPasswordToken = null;
                    user.ResetPasswordTokenExpiry = null;

                    await uow.SaveChangesAsync();

                    return false;
                }

                return true;
            }
        }

        #endregion
    }
}