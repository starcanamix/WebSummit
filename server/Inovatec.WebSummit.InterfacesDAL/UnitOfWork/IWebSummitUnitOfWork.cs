namespace Inovatec.WebSummit.InterfacesDAL.UnitOfWork
{
    public interface IWebSummitUnitOfWork : IUnitOfWork
    {
        IUserDAL UserDAL { get; }
        IFileStorageDAL FileStorageDAL { get; }
    }
}