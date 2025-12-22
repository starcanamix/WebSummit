using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/user/")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserUI _userUI;
        private readonly IUserService _userService;

        public UserController(IUserUI userUI, IUserService userService)
        {
            _userUI = userUI;
            _userService = userService;
        }

        [HttpGet("get-users")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersDto request)
        {
            return Ok(await _userUI.GetUsersAsync(request));
        }

        [HttpPut("{id}/approval")]
        [Authorize(Roles = RolesConst.Admin)]
        public async Task<IActionResult> UpdateApproval(int id, [FromBody] UpdateApprovalDto dto)
        {
            return Ok(await _userUI.UpdateApprovalAsync(id, (ApprovalStatus)dto.ApprovalStatus));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            return Ok(await _userUI.GetUserProfileAsync(id));
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetUser(long id)
        {
            return Ok(await _userUI.GetUserAsync(id));
        }

        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UserProfileModel model)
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
        public async Task<IActionResult> UploadProfilePicture([FromForm] UploadProfilePictureModel model)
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
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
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

        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies([FromQuery] string company)
        {
            return Ok(await _userUI.GetCompaniesAsync(company));
        }

        [HttpGet("company-users")]
        public async Task<IActionResult> GetUsersByCompanyName([FromQuery] string company, [FromQuery] string username)
        {
            return Ok(await _userUI.GetUsersByCompanyNameAsync(username, company));
        }
    }
}