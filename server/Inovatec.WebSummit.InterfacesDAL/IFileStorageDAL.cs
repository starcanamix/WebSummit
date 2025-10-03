using Inovatec.WebSummit.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IFileStorageDAL : IBaseDAL<FileStorage>
    {
        Task<FileStorage?> GetFileById(long id);
        Task<FileStorage?> GetFileByType(string type, int id);
        Task AddFile(FileStorage fileStorage);
    }
}
