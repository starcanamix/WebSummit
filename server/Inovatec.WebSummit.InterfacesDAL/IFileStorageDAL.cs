using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IFileStorageDAL : IBaseDAL<FileStorage>
    {
        Task<FileStorage?> GetFileByIdAsync(long id);
        Task<FileStorage?> GetFileByTypeAsync(string type, int id);
        Task AddFileAsync(FileStorage fileStorage);
    }
}
