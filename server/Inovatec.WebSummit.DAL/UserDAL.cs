using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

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
            return await _context.Users.FirstOrDefaultAsync(x => x.ResetPasswordToken == token);
        }

        public async Task<PaginationResult<User>> GetUsersAsync(string? firstName, string? lastName, string? email, string? role, int pageIndex, int pageSize, string? sortBy, bool? ascending, string? username, string? company)
        {

            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(username))
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).Contains(username) ||
                    u.Email.Contains(username)
                );

            if (!string.IsNullOrEmpty(firstName))
                query = query.Where(u => u.FirstName.Contains(firstName));

            if (!string.IsNullOrEmpty(lastName))
                query = query.Where(u => u.LastName.Contains(lastName));

            if (!string.IsNullOrEmpty(email))
                query = query.Where(u => u.Email.Contains(email));

            if (!string.IsNullOrEmpty(company))
                query = query.Where(u => u.Company.Contains(company));

            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.Role == role);

            var totalCount = await query.CountAsync();

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = (sortBy.ToLower(), ascending ?? true) switch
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
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Include(u => u.ProfilePictureNavigation)
                .ToListAsync();


            return new PaginationResult<User>
            {
                Items = items,
                Count = totalCount,
            };
        }

        public async Task<List<User>> GetUsersByCompanyNameAsync(string companyName)
        {
            return await _context.Users
                .Where(u => u.Company == companyName)
                .ToListAsync();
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