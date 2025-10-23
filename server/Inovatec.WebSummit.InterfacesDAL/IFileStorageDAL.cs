using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IFileStorageDAL : IBaseDAL<FileStorage>
    {
        Task<FileStorage?> GetFileByTypeAsync(string type, int id);
    }
}