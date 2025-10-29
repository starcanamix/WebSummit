using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class NotificationDAL : BaseDAL<Notification>, INotificationDAL
    {
        public async Task<ActionResultResponse<List<Notification>>> GetUserNotificationsAsync(long userId, int skip, int take)
        {
            var query = _context.Notifications.Where(n => n.UserId == userId);

            var total = await query.Where(n => !n.IsRead).CountAsync();

            return new ActionResultResponse<List<Notification>>
            {
                Data = await query
                    .OrderByDescending(n => n.RecievedAt)
                    .Skip(skip)
                    .Take(take).ToListAsync(),
                Count = total
            };
        }
    }
}