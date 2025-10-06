using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IUserBL
    {
        Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending);
        public Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus);
        /// <summary>
        /// Retrieves the user profile by user ID.
        /// </summary>
        /// <param name="id">The ID of the user whose profile is being requested.</param>
        /// <returns>Returns an ActionResultResponse containing the user data if found.</returns>
        Task<ActionResultResponse<User?>> GetUserProfile(int id);
        /// <summary>
        /// Updates specific fields of the user's profile based on the provided model.
        /// </summary>
        /// <param name="model">The model containing updated user profile information.</param>
        /// <returns>Returns an ActionResultResponse with a success message upon completion.</returns>
        Task<ActionResultResponse<string>> UpdateProfile(UserProfileModel model);

        /// <summary>
        /// Uploads or updates the user's profile picture.
        /// </summary>
        /// <param name="model">The model containing the user ID, file data, and MIME type.</param>
        Task<ActionResultResponse<string>> UploadProfilePicture(UploadProfilePictureModel model);

        /// <summary>
        /// Changes the user's password after verifying the current password.
        /// </summary>
        /// <param name="userId">The ID of the user whose password is being changed.</param>
        /// <param name="currentPassword">The user's current password.</param>
        /// <param name="newPassword">The new password to be set.</param>
        /// <returns>Returns an ActionResultResponse with a message indicating success or failure.</returns>
        Task<ActionResultResponse<string>> ChangePassword(int userId, string currentPassword, string newPassword);
    }
}
