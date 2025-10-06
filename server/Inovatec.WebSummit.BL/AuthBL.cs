using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.Response.Auth;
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

        /// <inheritdoc cref="IAuthBL.LoginAsync" />
        public async Task<ActionResultResponse<LoginResponse>> LoginAsync(string email, string password)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.GetUserByEmail(email);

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

                if((ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Pending || (ApprovalStatus)(user.ApprovalStatus) == ApprovalStatus.Disapproved)
                {
                    return new ActionResultResponse<LoginResponse>
                    {
                        Success = false,
                        Errors = new List<string>()
                    {
                        "Your account is not approved."
                    }
                    };

                }

                bool isPasswordValid = false;
                isPasswordValid = PasswordHelper.Verify(password, user.Password) ? true : false;

                if (!isPasswordValid)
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
                    }
                };
            }
        }

        public async Task<ActionResultResponse<SignupResponse>> SignupAsync(User user)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                bool existingUser = await unitOfWork.UserDAL.EmailExists(user.Email);
                if (existingUser)
                {
                    return new ActionResultResponse<SignupResponse>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "User with this email is already registered."
                        }
                    };
                }

                user.Password = PasswordHelper.EncryptPassword(user.Password);
                user.CreatedById = 6;
                user.CreatedBy = null;
                user.CreatedOn = DateTime.UtcNow;
                user.ApprovalStatus = (int)ApprovalStatus.Pending;

                await unitOfWork.UserDAL.InsertAsync(user);
                await unitOfWork.SaveChangesAsync();

                var insertedUser = await unitOfWork.UserDAL.GetUserByEmail(user.Email);
                if(insertedUser == null)
                {
                    return new ActionResultResponse<SignupResponse>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Server error: Failed to add user."
                        }
                    };
                }

                return new ActionResultResponse<SignupResponse>
                {
                    Success = true,
                    Data = new SignupResponse
                    {
                        Message = "Thank you for registering, your credentials have been saved. We’ll notify you via email once an administrator approves your access."
                    }
                };
            }
        }

        public async Task<ActionResultResponse<string>> GenerateResetTokenAsync(string email)
        {
            using(var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByEmail(email);
                if (user == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "No users registered with this email."
                        }
                    };
                }
               
                var token = Guid.NewGuid().ToString();
                user.ResetPasswordToken = token;
                user.ResetPasswordTokenExpiry = DateTime.UtcNow.AddMinutes(5);
                user.ResetPasswordTokenUsed = false;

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
                    Data = "Thanks! If your email is registered, we will send you an email for resetting the password."
                };
            }
        }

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

        public async Task<bool> ValidateResetToken(string token)
        {
            using(var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.GetUserByResetTokenAsync(token);

                if (user == null)
                    return false;

                if (user.ResetPasswordTokenExpiry < DateTime.UtcNow || user.ResetPasswordTokenUsed)
                {
                    user.ResetPasswordToken = null;
                    user.ResetPasswordTokenExpiry = null;
                    user.ResetPasswordTokenUsed = false;

                    await uow.SaveChangesAsync();

                    return false;
                }

                return true;
            }
        }
    }
}