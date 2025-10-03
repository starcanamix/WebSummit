using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class UserDAL : BaseDAL<User>, IUserDAL
    {
        /// <inheritdoc cref="IUserDAL.GetUserByEmail(string)"/>
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Email == email);
        }

        /// <inheritdoc cref="IUserDAL.GetUserById(long)"/>
        public async Task<User?> GetUserById(long id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <inheritdoc cref="IUserDAL.GetUserProfile(int)"/>
        public async Task<User?> GetUserProfile(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new User
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    JobTitle = u.JobTitle,
                    Company = u.Company,
                    Department = u.Department,
                    OfficeLocation = u.OfficeLocation,
                    Position = u.Position,
                    ProfilePicture = u.ProfilePicture,
                    ProfilePictureFile = u.ProfilePictureNavigation != null ? u.ProfilePictureNavigation.ObjectData : null,
                    MimeType = u.ProfilePictureNavigation != null ? u.ProfilePictureNavigation.MimeType : "",
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return user;
        }
    }
}