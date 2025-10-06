using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class UserBL: IUserBL
    {
        #region Declaring Services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IEmailService _emailService;

        #endregion

        public UserBL(IUnitOfWorkProvider unitOfWorkProvider, IEmailService emailService)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _emailService = emailService;
        }

        public async Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            { 
                return await uow.UserDAL.GetUsersAsync(firstName, lastName, email, role, pageIndex, pageSize, sortBy, ascending);
            }
        }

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
        public async Task<ActionResultResponse<User?>> GetUserProfile(int id)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                ActionResultResponse<User?> arr = new ActionResultResponse<User?>();
                var user =  await unitOfWork.UserDAL.GetUserProfile(id);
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
        public async Task<ActionResultResponse<string>> UpdateProfile(UserProfileModel model)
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
                arr.Data = "Successfully updated profile.";
                return arr;

            }
        }

        /// <inheritdoc cref="IUserBL.UploadProfilePicture"
        public async Task<ActionResultResponse<string>> UploadProfilePicture(UploadProfilePictureModel model)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                
                FileStorage? existingFile = await unitOfWork.FileStorageDAL.GetFileByType("User", model.UserId);

                using var memoryStream = new MemoryStream();
                await model.File.CopyToAsync(memoryStream);
                byte[] fileData = memoryStream.ToArray();

                if (existingFile != null) 
                {
                    existingFile.ObjectData = fileData;
                    existingFile.MimeType = model.MimeType;
                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    FileStorage fileStorage = new FileStorage
                    {
                        ObjectType = "User",
                        ObjectTypeId = model.UserId,
                        ObjectData = fileData,
                        MimeType = model.MimeType,
                    };

                    await unitOfWork.FileStorageDAL.AddFile(fileStorage);
                    await unitOfWork.SaveChangesAsync();
                    User u = new User();
                    u.Id = model.UserId;
                    u.ProfilePicture = fileStorage.Id;

                    unitOfWork.UserDAL.UpdateSpecificProperties(u,
                            x => x.ProfilePicture
                    );
                    await unitOfWork.SaveChangesAsync();
                }

                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = true;
                arr.Data = "Successfully uploaded picture.";
                return arr;
            }
        }

        /// <inheritdoc cref="IUserBL.ChangePassword"
        public async Task<ActionResultResponse<string>> ChangePassword(int userId, string currentPassword, string newPassword)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                User? user = await unitOfWork.UserDAL.GetUserById(userId);
                if (user != null)
                {
                    if (PasswordHelper.Verify(currentPassword, user.Password))
                    {
                        user.Password = PasswordHelper.EncryptPassword(newPassword);
                        await unitOfWork.SaveChangesAsync();
                        arr.Success = true;
                        arr.Data = "Successfully changed password.";
                    }
                    else
                    {
                        arr.Success = false;
                        arr.Data = "Current password is not valid.";
                    }
                }
                else
                {
                    arr.Success = false;
                    arr.Data = "User doesn't exist.";
                }
                return arr;
            }
        }
    }
}
