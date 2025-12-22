using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IUserUI
    {
        Task<PaginationResult<UserDto>> GetUsersAsync(GetUsersDto request);
        Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus);
        Task<ActionResultResponse<UserProfileModel>> GetUserProfileAsync(int id);
        Task<ActionResultResponse<UserDto>> GetUserAsync(long id);
        Task<ActionResultResponse<string>> UpdateProfileAsync(UserProfileModel model);
        Task<ActionResultResponse<string>> UploadProfilePictureAsync(UploadProfilePictureModel model);
        Task<ActionResultResponse<string>> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<ActionResultResponse<List<string>>> GetCompaniesAsync(string company);
        Task<ActionResultResponse<List<UserDto>>> GetUsersByCompanyNameAsync(string username, string company);
    }
}