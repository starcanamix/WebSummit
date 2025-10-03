using AutoMapper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Http;

namespace Inovatec.WebSummit.UI
{
    public class UserUI : IUserUI
    {
        private readonly IUserBL _userBL;
        private readonly IMapper _mapper;

        public UserUI(IUserBL userBL, IMapper mapper)
        {
            _userBL = userBL;
            _mapper = mapper;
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
