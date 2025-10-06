﻿using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
﻿using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IUserUI
    {
        Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending);
        Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus);
        Task<ActionResultResponse<UserProfileModel>> GetUserProfile(int id);
        Task<ActionResultResponse<string>> UpdateProfile(UserProfileModel model);
        Task<ActionResultResponse<string>> UploadProfilePicture(UploadProfilePictureModel model);
        Task<ActionResultResponse<string>> ChangePassword(int userId, string currentPassword,  string newPassword);
    }
}
