using AutoMapper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class UserUI: IUserUI
    {
        #region Injected services

        private readonly IUserBL _userBL;
        private readonly IMapper _mapper;

        #endregion

        public UserUI(IUserBL userBL, IMapper mapper)
        {
            _userBL = userBL;
            _mapper = mapper;
        }

        #region Implementation of IUserUI

        public Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending, string? username, string? company)
        {
            return _userBL.GetUsersAsync(firstName, lastName, email, role, pageIndex, pageSize, sortBy, ascending, username, company);
        }

        public Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus)
        {
            return _userBL.UpdateApprovalAsync(id, approvalStatus);
        }

        public async Task<ActionResultResponse<UserProfileModel>> GetUserProfileAsync(int id)
        {
            ActionResultResponse<User?> u = await _userBL.GetUserProfileAsync(id);
            ActionResultResponse<UserProfileModel> arr = new ActionResultResponse<UserProfileModel>();
            arr.Success = u.Success;
            arr.Data = _mapper.Map<UserProfileModel>(u.Data);
            return arr;
        }

        public async Task<ActionResultResponse<UserDto>> GetUserAsync(long id)
        {
            User? user = await _userBL.GetUserAsync(id);
            ActionResultResponse<UserDto> response = new();

            if(user != null)
            {
                UserDto userDto = _mapper.Map<UserDto>(user);
                response.Success = true;
                response.Data = userDto;
            }
            else
            {
                response.Success = false;
                response.Errors = new List<string>
                {
                    "User does not exist"
                };
            }

            return response;
        }

        public Task<ActionResultResponse<string>> UpdateProfileAsync(UserProfileModel model)
        {
            return _userBL.UpdateProfileAsync(model);
        }

        public async Task<ActionResultResponse<string>> UploadProfilePictureAsync(UploadProfilePictureModel model)
        {
            byte[] fileData;
            using (var memoryStream = new MemoryStream())
            {
                await model.File.CopyToAsync(memoryStream);
                fileData = memoryStream.ToArray();
            }
            return await _userBL.UploadProfilePictureAsync(fileData, model.UserId, model.MimeType);
        }

        public Task<ActionResultResponse<string>> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            return _userBL.ChangePasswordAsync(userId, currentPassword, newPassword);
        }

        public Task<ActionResultResponse<List<string>>> GetCompaniesAsync(string company)
        {
            return _userBL.GetCompaniesAsync(company);
        }

        #endregion
    }
}