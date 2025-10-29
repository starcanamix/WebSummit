using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class NotificationBL : INotificationBL
    {
        #region Declaring Services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;

        #endregion

        public NotificationBL(IUnitOfWorkProvider unitOfWorkProvider)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
        }

        public async Task<ActionResultResponse<List<Notification>>> GetUserNotificationsAsync(long userId, int skip, int take)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                ActionResultResponse<List<Notification>> resultResponse = await uow.NotificationDAL.GetUserNotificationsAsync(userId, skip, take);

                if(resultResponse.Data != null)
                {
                    resultResponse.Success = true;
                    return resultResponse;
                }
                else
                {
                    resultResponse.Success = false;
                    return resultResponse;
                }
            }
        }

        public async Task<ActionResultResponse<string>> MarkAsReadAsync(long id)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Notification notif = new Notification();
                notif.Id = id;
                notif.IsRead = true;

                uow.NotificationDAL.UpdateSpecificProperties(notif,
                        x => x.IsRead
                );
                await uow.SaveChangesAsync();

                return new ActionResultResponse<string> { Success = true, Data = "" };
            }
        }

        public async Task<ActionResultResponse<string>> MarkAsUnreadAsync(long id)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Notification notif = new Notification();
                notif.Id = id;
                notif.IsRead = false;

                uow.NotificationDAL.UpdateSpecificProperties(notif,
                        x => x.IsRead
                );
                await uow.SaveChangesAsync();

                return new ActionResultResponse<string> { Success = true, Data = "" };
            }
        }

        public async Task<ActionResultResponse<string>> MarkAllAsReadAsync(long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                List<Notification> notifs = await uow.NotificationDAL.FindAllBySpecificPropertiesAsync(x => x.UserId == userId);
                foreach (Notification notif in notifs)
                {
                    notif.IsRead = true;
                }
                await uow.SaveChangesAsync();

                return new ActionResultResponse<string> { Success = true, Data = "" };
            }
        }
        public async Task<ActionResultResponse<Notification>> AddNotificationAsync(Notification notification)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                await uow.NotificationDAL.InsertAsync(notification);
                await uow.SaveChangesAsync();

                return new ActionResultResponse<Notification>
                {
                    Success = true,
                    Data = notification
                };
            }
        }
    }
}