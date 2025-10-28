using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IUserUI
    {
        Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending, string? username, string? company);
        Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus);
        Task<ActionResultResponse<UserProfileModel>> GetUserProfileAsync(int id);
        Task<ActionResultResponse<UserDto>> GetUserAsync(long id);
        Task<ActionResultResponse<string>> UpdateProfileAsync(UserProfileModel model);
        Task<ActionResultResponse<string>> UploadProfilePictureAsync(UploadProfilePictureModel model);
        Task<ActionResultResponse<string>> ChangePasswordAsync(int userId, string currentPassword,  string newPassword);
        Task<ActionResultResponse<List<string>>> GetCompaniesAsync(string company);
    }
}