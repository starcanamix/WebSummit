namespace Inovatec.WebSummit.InterfacesDAL.UnitOfWork
{
    public interface IWebSummitUnitOfWork : IUnitOfWork
    {
        IUserDAL UserDAL { get; }
        IChatDAL ChatDAL{ get; }
        IMessageDAL MessageDAL { get; }
        IFileStorageDAL FileStorageDAL { get; }
        INotificationDAL NotificationDAL { get; }
        IChatParticipantDAL ChatParticipantDAL{ get; }
    }
}