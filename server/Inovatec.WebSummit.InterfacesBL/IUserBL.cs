using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Enum;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IUserBL
    {
        Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending, string? username, string? company);

        /// <summary>
        /// Updates the approval status of a user and sends an email notification about the status change.
        /// </summary>
        /// <param name="id">The ID of the user whose approval status is being updated.</param>
        /// <param name="approvalStatus">The new approval status to assign to the user.</param>
        /// <returns>True if the update and email notification were successful; otherwise, false.</returns>
        public Task<bool> UpdateApprovalAsync(int id, ApprovalStatus approvalStatus);

        /// <summary>
        /// Retrieves the user profile by user ID.
        /// </summary>
        /// <param name="id">The ID of the user whose profile is being requested.</param>
        /// <returns>Returns an ActionResultResponse containing the user data if found.</returns>
        Task<ActionResultResponse<User?>> GetUserProfileAsync(int id);

        /// <summary>
        /// Updates specific fields of the user's profile based on the provided model.
        /// </summary>
        /// <param name="model">The model containing updated user profile information.</param>
        /// <returns>Returns an ActionResultResponse with a success message upon completion.</returns>
        Task<ActionResultResponse<string>> UpdateProfileAsync(UserProfileModel model);

        /// <summary>
        /// Uploads or updates the user's profile picture.
        /// </summary>
        /// <param name="fileData">Picture converted in bytes</param>
        /// <param name="userId">Id of a user</param>
        /// <param name="mimeType">Mime type of a picture</param>
        /// <returns></returns>
        Task<ActionResultResponse<string>> UploadProfilePictureAsync(byte[] fileData, int userId, string mimeType);

        /// <summary>
        /// Changes the user's password after verifying the current password.
        /// </summary>
        /// <param name="userId">The ID of the user whose password is being changed.</param>
        /// <param name="currentPassword">The user's current password.</param>
        /// <param name="newPassword">The new password to be set.</param>
        /// <returns>Returns an ActionResultResponse with a message indicating success or failure.</returns>
        Task<ActionResultResponse<string>> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        Task<User?> GetUserAsync(long id);

        Task<ActionResultResponse<List<string>>> GetCompaniesAsync(string company);
    }
}