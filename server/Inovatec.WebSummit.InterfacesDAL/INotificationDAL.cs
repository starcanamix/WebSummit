using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface INotificationDAL : IBaseDAL<Notification>
    {
        Task<ActionResultResponse<List<Notification>>> GetUserNotificationsAsync(long userId, int skip, int take);
    }
}