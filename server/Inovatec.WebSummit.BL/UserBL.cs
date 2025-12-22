using AutoMapper;
using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class UserBL : IUserBL
    {
        #region Declaring Services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        #endregion

        public UserBL(IUnitOfWorkProvider unitOfWorkProvider, IEmailService emailService, IMapper mapper)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _emailService = emailService;
            _mapper = mapper;
        }

        #region Implementations

        public async Task<PaginationResult<UserDto>> GetUsersAsync(GetUsersDto data)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                PaginationResult<User> users = await uow.UserDAL.GetUsersAsync(data);

                List<UserDto> userDtos = _mapper.Map<List<UserDto>>(users.Items);

                return new PaginationResult<UserDto>
                {
                    Items = userDtos,
                    Count = users.Count
                };
            }
        }
        public async Task<ActionResultResponse<List<string>>> GetCompaniesAsync(string company)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                List<string> companies = await uow.UserDAL.GetCompaniesAsync(company);

                return new ActionResultResponse<List<string>>
                {
                    Success = true,
                    Data = companies,
                };
            }
        }
        public async Task<ActionResultResponse<List<UserDto>>> GetUsersByCompanyNameAsync(string username, string company)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                List<User> users = await uow.UserDAL.GetUsersByCompanyNameAsync(company, username);

                List<UserDto> userDtos = _mapper.Map<List<UserDto>>(users);

                return new ActionResultResponse<List<UserDto>>
                {
                    Success = true,
                    Data = userDtos,
                };
            }
        }

        /// <inheritdoc cref="IUserBL.UpdateApprovalAsync(int, ApprovalStatus)"/>
        public async Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                var user = await uow.UserDAL.FindByIdAsync(id);

                if (user == null)
                    return false;

                user.ApprovalStatus = (int)approvalStatus;
                await uow.SaveChangesAsync();


                var template = EmailTemplateHelper.LoadTemplate("StatusChangeTemplate.html");

                var body = EmailTemplateHelper.ReplacePlaceholders(template, new Dictionary<string, string>
                {
                    { "Status", approvalStatus.ToString() }
                });

                await _emailService.SendEmailAsync(user.Email, "Account Status Changed", body);

                return true;
            }
        }

        /// <inheritdoc cref="IUserBL.GetUserProfile"
        public async Task<ActionResultResponse<User?>> GetUserProfileAsync(int id)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                ActionResultResponse<User?> arr = new ActionResultResponse<User?>();
                var user = await unitOfWork.UserDAL.GetUserProfileAsync(id);
                if (user != null)
                {
                    arr.Success = true;
                    arr.Data = user;
                    return arr;
                }
                else
                {
                    arr.Success = false;
                    arr.Data = user;
                    return arr;
                }
            }
        }

        /// <inheritdoc cref="IUserBL.UpdateProfile"
        public async Task<ActionResultResponse<string>> UpdateProfileAsync(UserProfileModel model)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                User u = new User();
                u.Id = model.Id;
                u.FirstName = model.FirstName;
                u.LastName = model.LastName;
                u.Company = model.Company;
                u.JobTitle = model.JobTitle;
                u.Department = model.Department;
                u.OfficeLocation = model.OfficeLocation;
                u.Position = model.Position;

                unitOfWork.UserDAL.UpdateSpecificProperties(u,
                        x => x.FirstName,
                        x => x.LastName,
                        x => x.Company,
                        x => x.JobTitle,
                        x => x.Department,
                        x => x.OfficeLocation,
                        x => x.Position
                );
                await unitOfWork.SaveChangesAsync();

                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = true;
                arr.Data = "updatedProfileSucc";
                return arr;

            }
        }

        /// <inheritdoc cref="IUserBL.UploadProfilePicture"
        public async Task<ActionResultResponse<string>> UploadProfilePictureAsync(byte[] fileData, int userId, string mimeType)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {

                FileStorage? existingFile = await unitOfWork.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, userId);

                if (existingFile != null)
                {
                    existingFile.ObjectData = fileData;
                    existingFile.MimeType = mimeType;
                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    FileStorage fileStorage = new FileStorage
                    {
                        ObjectType = RolesConst.User,
                        ObjectTypeId = userId,
                        ObjectData = fileData,
                        MimeType = mimeType,
                    };

                    await unitOfWork.FileStorageDAL.InsertAsync(fileStorage);
                    await unitOfWork.SaveChangesAsync();
                    User u = new User();
                    u.Id = userId;
                    u.ProfilePicture = fileStorage.Id;

                    unitOfWork.UserDAL.UpdateSpecificProperties(u,
                            x => x.ProfilePicture
                    );
                    await unitOfWork.SaveChangesAsync();
                }

                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = true;
                arr.Data = "updatedPictureSucc";
                return arr;
            }
        }

        /// <inheritdoc cref="IUserBL.ChangePassword"
        public async Task<ActionResultResponse<string>> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                User? user = await unitOfWork.UserDAL.FindByIdAsync(userId);
                if (user != null)
                {
                    if (PasswordHelper.Verify(currentPassword, user.Password))
                    {
                        user.Password = PasswordHelper.EncryptPassword(newPassword);
                        await unitOfWork.SaveChangesAsync();
                        arr.Success = true;
                        arr.Data = "succPass";
                    }
                    else
                    {
                        arr.Success = false;
                        arr.Data = "passNoValid";
                    }
                }
                else
                {
                    arr.Success = false;
                    arr.Data = "userNotFound";
                }
                return arr;
            }
        }

        public async Task<User?> GetUserAsync(long id)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                return await uow.UserDAL.GetUserByIdAsync(id);
            }
        }

        #endregion
    }
}