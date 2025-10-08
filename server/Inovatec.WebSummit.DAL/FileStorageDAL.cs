using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class FileStorageDAL : BaseDAL<FileStorage>, IFileStorageDAL
    {
        public async Task<FileStorage?> GetFileByIdAsync(long id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<FileStorage?> GetFileByTypeAsync(string type, int id)
        {
            return await _dbSet
                    .FirstOrDefaultAsync(f => f.ObjectType == type && f.ObjectTypeId == id);
        }

        public async Task AddFileAsync(FileStorage fileStorage)
        {
            await _dbSet.AddAsync(fileStorage);
        }
    }
}
