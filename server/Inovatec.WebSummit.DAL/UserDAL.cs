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

        public async Task<bool> EmailExists(string email)
        {
            return await _context.Users.AnyAsync(x => x.Email == email);
        }

        public async Task<User?> GetUserByResetTokenAsync(string token)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.ResetPasswordToken == token);
        }

        public async Task<PaginationResult<UserDto>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending)
        {

            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(firstName))
                query = query.Where(u => u.FirstName.Contains(firstName));

            if (!string.IsNullOrEmpty(lastName))
                query = query.Where(u => u.LastName.Contains(lastName));

            if (!string.IsNullOrEmpty(email))
                query = query.Where(u => u.Email.Contains(email));

            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.Role == role);

            var totalCount = await query.CountAsync();

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = (sortBy.ToLower(), ascending ?? true) switch
                {
                    ("name", true) => query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName),
                    ("name", false) => query.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName),

                    ("createdat", true) => query.OrderBy(u => u.CreatedOn),
                    ("createdat", false) => query.OrderByDescending(u => u.CreatedOn),

                    _ => query.OrderByDescending(u => u.CreatedOn)
                };
            }
            else
            {
                query = query.OrderByDescending(u => u.CreatedOn);
            }

            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var finalItems = items.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Role = u.Role,
                ApprovalStatus = u.ApprovalStatus,
                CreatedAt = u.CreatedOn
            }).ToList();

            return new PaginationResult<UserDto>
            {
                Items = finalItems,
                Count = totalCount
            };
        }
    }
}