using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/notification/")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        #region UI services

        private readonly INotificationUI _notificationUI;

        #endregion

        public NotificationController(INotificationUI notificationUI)
        {
            _notificationUI = notificationUI;
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserNotifications(long id, [FromQuery] int skip, [FromQuery] int take)
        {
            return Ok(await _notificationUI.GetUserNotificationsAsync(id, skip, take));
        }

        [HttpPut("{id}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(long id)
        {
            return Ok(await _notificationUI.MarkAsReadAsync(id));
        }

        [HttpPut("{id}/unread")]
        [Authorize]
        public async Task<IActionResult> MarkAsUnread(long id)
        {
            return Ok(await _notificationUI.MarkAsUnreadAsync(id));
        }

        [HttpPut("{userId}/all-read")]
        [Authorize]
        public async Task<IActionResult> MarkAllAsRead(long userId)
        {
            return Ok(await _notificationUI.MarkAllAsReadAsync(userId));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddNotification([FromBody] AddNotificationDto n)
        {
            return Ok(await _notificationUI.AddNotificationAsync(n));
        }
    }
}
