using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Inovatec.WebSummit.DAL
{
    public class UserDAL : BaseDAL<User>, IUserDAL
    {
        /// <inheritdoc cref="IUserDAL.FindUserByEmailAsync(string)"/>
        public async Task<User?> FindUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.ProfilePictureNavigation)
                .FirstOrDefaultAsync(x => EF.Functions.Collate(x.Email, "Latin1_General_CS_AS") == email);
        }

        /// <inheritdoc cref="IUserDAL.GetUserByIdAsync(long)"/>
        public async Task<User?> GetUserByIdAsync(long id)
        {
            return await _context.Users
                .Include(u => u.ProfilePictureNavigation)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<User>> GetUsersByIdsAsync(List<long> userIds)
        {
            return await _context.Users
                .Include(u => u.ProfilePictureNavigation)
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();
        }

        /// <inheritdoc cref="IUserDAL.GetUserProfileAsync(int)"/>
        public async Task<User?> GetUserProfileAsync(int id)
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

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(x => x.Email == email);
        }

        public async Task<User?> GetUserByResetTokenAsync(string token)
        {
            /* 
             * var user = await _context.Users.Where(x => x.ResetPasswordToken == token).Select(x => new { x.Id, x.ResetPasswordExpiryTime }).FirstOrDefaultAsync();
             * return new User { Id = user.Id, ResetPasswordExpiryTime = user.ResetPasswordExpiryTime };
             */
            return await _context.Users.FirstOrDefaultAsync(x => x.ResetPasswordToken == token);
        }

        public async Task<PaginationResult<User>> GetUsersAsync(GetUsersDto data)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(data.Username))
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).Contains(data.Username) ||
                    u.Email.Contains(data.Username)
                );

            if (!string.IsNullOrEmpty(data.FirstName))
                query = query.Where(u => u.FirstName.Contains(data.FirstName));

            if (!string.IsNullOrEmpty(data.LastName))
                query = query.Where(u => u.LastName.Contains(data.LastName));

            if (!string.IsNullOrEmpty(data.Email))
                query = query.Where(u => u.Email.Contains(data.Email));

            if (!string.IsNullOrEmpty(data.Company))
                query = query.Where(u => u.Company.Contains(data.Company));

            if (!string.IsNullOrEmpty(data.Role))
                query = query.Where(u => u.Role == data.Role);

            var totalCount = await query.CountAsync();

            if (!string.IsNullOrEmpty(data.SortBy))
            {
                query = (data.SortBy.ToLower(), data.Ascending) switch
                {
                    ("name", true) => query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName),
                    ("name", false) => query.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName),

                    ("createdon", true) => query.OrderBy(u => u.CreatedOn),
                    ("createdon", false) => query.OrderByDescending(u => u.CreatedOn),

                    _ => query.OrderByDescending(u => u.CreatedOn)
                };
            }
            else
            {
                query = query.OrderByDescending(u => u.CreatedOn);
            }

            var items = await query
                .Skip((data.PageIndex - 1) * data.PageSize)
                .Take(data.PageSize)
                .Include(u => u.ProfilePictureNavigation)
                .ToListAsync();


            return new PaginationResult<User>
            {
                Items = items,
                Count = totalCount,
            };
        }

        public async Task<List<User>> GetUsersByCompanyNameAsync(string company, string? username)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(username))
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).Contains(username) ||
                    u.Email.Contains(username)
                );

            var items = await query
            .Where(u => u.Company == company)
            .Include(u => u.ProfilePictureNavigation)
            .ToListAsync();

            return items;
        }

        public async Task<List<string>> GetCompaniesAsync(string company)
        {
            return await _context.Users
                .Select(u => u.Company)
                .Where(c => c.Contains(company))
                .Distinct()
                .ToListAsync();
        }
    }
}