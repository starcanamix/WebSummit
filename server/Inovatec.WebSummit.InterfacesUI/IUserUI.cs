using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IUserUI
    {
        Task<ActionResultResponse<UserProfileModel>> GetUserProfile(int id);
        Task<ActionResultResponse<string>> UpdateProfile(UserProfileModel model);
        Task<ActionResultResponse<string>> UploadProfilePicture(UploadProfilePictureModel model);
        Task<ActionResultResponse<string>> ChangePassword(int userId, string currentPassword,  string newPassword);
    }
}
