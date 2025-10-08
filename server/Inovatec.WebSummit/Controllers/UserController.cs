﻿using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Microsoft.AspNetCore.Authorization;
﻿using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/user/")]
    [ApiController]
    public class UserController : ControllerBase
    {
        #region Services

        private readonly IUserUI _userUI;
        private readonly IUserService _userService;

        #endregion

        public UserController(IUserUI userUI, IUserService userService)
        {
            _userUI = userUI;
            _userService = userService;
        }

        [HttpGet("get-users")]
        [Authorize(Roles = RolesConst.Admin)]
        public async Task<IActionResult> GetUsersAsync([FromQuery] string? firstName, [FromQuery] string? lastName, [FromQuery] string? email, [FromQuery] string? role, [FromQuery] string? sortBy, [FromQuery] bool? ascending, [FromQuery] int pageIndex = 1, int pageSize = 10)
        {
            return Ok(await _userUI.GetUsersAsync(firstName, lastName, email, role, pageIndex, pageSize, sortBy, ascending));
        }

        [HttpPut("{id}/approval")]
        [Authorize(Roles = RolesConst.Admin)]
        public async Task<IActionResult> UpdateApprovalAsync(int id, [FromBody] UpdateApprovalDto dto)
        {
            return Ok(await _userUI.UpdateApprovalAsync(id, (ApprovalStatus)dto.ApprovalStatus));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfileAsync(int id)
        {
            return Ok(await _userUI.GetUserProfileAsync(id));
        }

        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> UpdateProfileAsync([FromBody] UserProfileModel model)
        {
            if (_userService.GetCurrentUserId() != model.Id)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "unauthorized";
                return Ok(arr);
            }
            return Ok(await _userUI.UpdateProfileAsync(model));
        }

        [HttpPost("upload-profile-picture")]
        [Authorize]
        public async Task<IActionResult> UploadProfilePictureAsync([FromForm] UploadProfilePictureModel model)
        {
            ActionResultResponse<string> arr = new ActionResultResponse<string>();
            if (model.File == null || model.File.Length == 0)
            {
                arr.Success = false;
                arr.Data = "noFile";
                return Ok(arr);
            }
            else if (_userService.GetCurrentUserId() != model.UserId)
            {
                arr.Success = false;
                arr.Data = "unauthorized";
                return Ok(arr);
            }
            return Ok(await _userUI.UploadProfilePictureAsync(model));
        }

        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordModel model)
        {
            if (_userService.GetCurrentUserId() != model.UserId)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "unauthorized";
                return Ok(arr);
            }

            return Ok(await _userUI.ChangePasswordAsync(model.UserId, model.CurrentPassword, model.NewPassword));
        }
    }
}
