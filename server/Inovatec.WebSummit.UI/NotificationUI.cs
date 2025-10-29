using AutoMapper;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;
using System;

namespace Inovatec.WebSummit.UI
{
    public class NotificationUI : INotificationUI
    {
        #region Injected services

        private readonly INotificationBL _notificationBL;
        private readonly IMapper _mapper;

        #endregion

        public NotificationUI(INotificationBL notificationBL, IMapper mapper)
        {
            _notificationBL = notificationBL;
            _mapper = mapper;
        }

        public Task<ActionResultResponse<List<Notification>>> GetUserNotificationsAsync(long userId, int skip, int take)
        {
            return _notificationBL.GetUserNotificationsAsync(userId, skip, take);
        }
        public Task<ActionResultResponse<string>> MarkAsReadAsync(long id)
        {
            return _notificationBL.MarkAsReadAsync(id);
        }
        public Task<ActionResultResponse<string>> MarkAsUnreadAsync(long id)
        {
            return _notificationBL.MarkAsUnreadAsync(id);
        }
        public Task<ActionResultResponse<string>> MarkAllAsReadAsync(long userId)
        {
            return _notificationBL.MarkAllAsReadAsync(userId);
        }
        public Task<ActionResultResponse<Notification>> AddNotificationAsync(AddNotificationDto notification)
        {
            Notification n = _mapper.Map<Notification>(notification);
            return _notificationBL.AddNotificationAsync(n);
        }
    }
}