using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class FileStorageDAL : BaseDAL<FileStorage>, IFileStorageDAL
    {
        public async Task<FileStorage?> GetFileById(long id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<FileStorage?> GetFileByType(string type, int id)
        {
            return await _dbSet
                    .FirstOrDefaultAsync(f => f.ObjectType == type && f.ObjectTypeId == id);
        }

        public async Task AddFile(FileStorage fileStorage)
        {
            await _dbSet.AddAsync(fileStorage);
        }
    }
}
