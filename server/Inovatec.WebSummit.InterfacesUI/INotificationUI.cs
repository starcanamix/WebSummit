using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface INotificationUI
    {
        Task<ActionResultResponse<List<Notification>>> GetUserNotificationsAsync(long userId, int skip, int take);
        Task<ActionResultResponse<string>> MarkAsReadAsync(long id);
        Task<ActionResultResponse<string>> MarkAsUnreadAsync(long id);
        Task<ActionResultResponse<string>> MarkAllAsReadAsync(long userId);
        Task<ActionResultResponse<Notification>> AddNotificationAsync(AddNotificationDto notification);
    }
}