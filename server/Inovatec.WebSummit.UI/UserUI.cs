﻿using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;
using System.Globalization;
﻿using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace Inovatec.WebSummit.UI
{
    public class UserUI: IUserUI
    {
        private readonly IUserBL _userBL;
        private readonly IMapper _mapper;

        public UserUI(IUserBL userBL, IMapper mapper)
        {
            _userBL = userBL;
            _mapper = mapper;
        }

        public Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending)
        {
            return _userBL.GetUsersAsync(firstName, lastName, email, role, pageIndex, pageSize, sortBy, ascending);
        }

        public Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus)
        {
            return _userBL.UpdateApprovalAsync(id, approvalStatus);
        }

        public async Task<ActionResultResponse<UserProfileModel>> GetUserProfile(int id)
        {
            ActionResultResponse<User?> u = await _userBL.GetUserProfile(id);
            ActionResultResponse<UserProfileModel> arr = new ActionResultResponse<UserProfileModel>();
            arr.Success = u.Success;
            arr.Data = _mapper.Map<UserProfileModel>(u.Data);
            return arr;
        }

        public Task<ActionResultResponse<string>> UpdateProfile(UserProfileModel model)
        {
            return _userBL.UpdateProfile(model);
        }

        public Task<ActionResultResponse<string>> UploadProfilePicture(UploadProfilePictureModel model)
        {
            return _userBL.UploadProfilePicture(model);
        }

        public Task<ActionResultResponse<string>> ChangePassword(int userId, string currentPassword, string newPassword)
        {
            return _userBL.ChangePassword(userId, currentPassword, newPassword);
        }
    }
}
