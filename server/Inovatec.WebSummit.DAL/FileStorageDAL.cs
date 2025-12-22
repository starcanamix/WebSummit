using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class FileStorageDAL : BaseDAL<FileStorage>, IFileStorageDAL
    {
        public async Task<FileStorage?> GetFileByTypeAsync(string type, int id)
        {
            return await _context.FileStorages
                    .FirstOrDefaultAsync(f => f.ObjectType == type && f.ObjectTypeId == id);
        }

        public async Task AddFileAsync(FileStorage fileStorage)
        {
            await _dbSet.AddAsync(fileStorage);
        }

        public async Task<List<FileStorage>> GetFilesByUserIdsAsync(List<long> userIds)
        {
            return await _context.FileStorages
                .Where(f =>
                    f.ObjectType == RolesConst.User
                    && userIds.Contains(f.ObjectTypeId))
                .ToListAsync();
        }
    }
}