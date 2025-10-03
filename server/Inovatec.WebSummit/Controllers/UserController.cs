using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.InterfacesUI;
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            return Ok(await _userUI.GetUserProfile(id));
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserProfileModel model)
        {
            if (_userService.GetCurrentUserId() != model.Id)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "Unauthorized.";
                return Ok(arr);
            }
            return Ok(await _userUI.UpdateProfile(model));
        }

        [HttpPost("upload-profile-picture")]
        public async Task<IActionResult> UploadProfilePicture([FromForm] UploadProfilePictureModel model)
        {
            ActionResultResponse<string> arr = new ActionResultResponse<string>();
            if (model.File == null || model.File.Length == 0)
            {
                arr.Success = false;
                arr.Data = "No file uploaded.";
                return Ok(arr);
            }
            else if (_userService.GetCurrentUserId() != model.UserId)
            {
                arr.Success = false;
                arr.Data = "Unauthorized.";
                return Ok(arr);
            }
            return Ok(await _userUI.UploadProfilePicture(model));
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            if (_userService.GetCurrentUserId() != model.UserId)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "Unauthorized.";
                return Ok(arr);
            }

            return Ok(await _userUI.ChangePassword(model.UserId, model.CurrentPassword, model.NewPassword));
        }
    }
}