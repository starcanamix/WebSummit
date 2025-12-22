using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Request.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Authorize]
    [Route("api/chat")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        #region Injected services

        private readonly IChatUI _chatUI;

        #endregion

        public ChatController(IChatUI chatUI)
        {
            _chatUI = chatUI;
        }

        [HttpGet("chats")]
        public async Task<IActionResult> GetUserChats([FromQuery] long userId, [FromQuery] string name = "", [FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            return Ok(await _chatUI.GetUserChatsAsync(userId, name, skip, take));
        }

        [HttpGet("chat-ids")]
        public async Task<IActionResult> GetUserChatIds([FromQuery] long userId)
        {
            return Ok(await _chatUI.GetUserChatIdsAsync(userId));
        }

        [HttpGet("")]
        public async Task<IActionResult> GetChatById([FromQuery] long chatId)
        {
            return Ok(await _chatUI.GetChatByIdAsync(chatId));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateChat([FromBody] CreateChatRequest request)
        {
            return Ok(await _chatUI.CreateChatAsync(request));
        }

        [HttpPost("create-company")]
        public async Task<IActionResult> CreateCompanyChat([FromBody] CreateChatRequest request)
        {
            return Ok(await _chatUI.CreateCompanyChatAsync(request));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteChat([FromQuery] long chatId)
        {
            return Ok(await _chatUI.DeleteChatAsync(chatId));
        }


        [HttpGet("{chatId}/messages")]
        public async Task<IActionResult> GetChatMessages(long chatId, [FromQuery] int skip = 0, [FromQuery] int take = 100)
        {
            return Ok(await _chatUI.GetChatMessages(chatId, skip, take));
        }

        [HttpPost("{chatId}/messages")]
        public async Task<IActionResult> SendMessage(long chatId, [FromBody] SendMessageRequest request)
        {
            return Ok(await _chatUI.SaveMessage(chatId, request.SenderId, request.Content));
        }

        [HttpPut("rename")]
        public async Task<IActionResult> RenameGroupChat([FromBody] RenameChatRequest request)
        {
            return Ok(await _chatUI.RenameGroupChat(request.ChatId, request.ChatName));
        }

        [HttpPut("reset-unread")]
        public async Task<IActionResult> ResetUnreadMessages([FromBody] ChatUserRequest request)
        {
            return Ok(await _chatUI.ResetUnreadMessagesAsync(request.ChatId, request.UserId));
        }

        [HttpPut("new-unread")]
        public async Task<IActionResult> UnreadMessageReceived([FromBody] ChatUserRequest request)
        {
            return Ok(await _chatUI.UnreadMessageReceived(request.ChatId, request.UserId));
        }

        [HttpDelete("leave")]
        public async Task<IActionResult> LeaveChat([FromQuery] long chatId, [FromQuery] long userId)
        {
            return Ok(await _chatUI.LeaveChat(chatId, userId));
        }

        [HttpPut("join")]
        public async Task<IActionResult> JoinChat([FromBody] ChatUserRequest request)
        {
            return Ok(await _chatUI.JoinChat(request.ChatId, request.UserId));
        }

        [HttpPut("copy")]
        public async Task<IActionResult> CopyChatMessages([FromBody] CopyChatMessagesRequest request )
        {
            return Ok(await _chatUI.CopyChatMessagesAsync(request));
        }
    }
}