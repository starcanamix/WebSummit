using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.Request.Chat;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class ChatUI : IChatUI
    {
        #region Injected services

        private readonly IChatBL _chatBL;

        public ChatUI(IChatBL chatBL)
        {
            _chatBL = chatBL;
        }

        #endregion

        #region Implementation of IChatUI

        public async Task<ActionResultResponse<List<ChatDto>>> GetUserChatsAsync(long userId, string name, int skip, int take)
        {
            return await _chatBL.GetUserChatsAsync(userId, name, skip, take);
        }
        public async Task<ActionResultResponse<List<long>>> GetUserChatIdsAsync(long userId)
        {
            return await _chatBL.GetUserChatIdsAsync(userId);
        }

        public async Task<ActionResultResponse<ChatDto>> GetChatByIdAsync(long chatId)
        {
            return await _chatBL.GetChatByIdAsync(chatId);
        }

        public async Task<ActionResultResponse<ChatDto>> CreateChatAsync(CreateChatRequest request)
        {
            return await _chatBL.CreateChatAsync(request.UserIds, request.AdminId, request.ChatName);
        }

        public async Task<ActionResultResponse<ChatDto>> CreateCompanyChatAsync(CreateChatRequest request)
        {
            return await _chatBL.CreateCompanyChatAsync(request);
        }

        public async Task<ActionResultResponse<string>> DeleteChatAsync(long chatId)
        {
            return await _chatBL.DeleteChatAsync(chatId);
        }

        public async Task<ActionResultResponse<List<MessageDto>>> GetChatMessages(long chatId, int skip, int take)
        {
            return await _chatBL.GetChatMessages(chatId, skip, take);
        }

        public async Task<ActionResultResponse<MessageDto>> SaveMessage(long chatId, long senderId, string content)
        {
            return await _chatBL.SaveMessage(chatId, senderId, content);
        }

        public async Task<ActionResultResponse<string>> RenameGroupChat(long chatId, string chatName)
        {
            return await _chatBL.RenameGroupChat(chatId, chatName);
        }

        public async Task<ActionResultResponse<string>> ResetUnreadMessagesAsync(long chatId, long userId)
        {
            return await _chatBL.ResetUnreadMessagesAsync(chatId, userId);
        }

        public async Task<ActionResultResponse<string>> UnreadMessageReceived(long chatId, long userId)
        {
            return await _chatBL.UnreadMessageReceived(chatId, userId);
        }

        public async Task<ActionResultResponse<string>> LeaveChat(long chatId, long userId)
        {
            return await _chatBL.LeaveChat(chatId, userId);
        }

        public async Task<ActionResultResponse<string>> JoinChat(long chatId, long userId)
        {
            return await _chatBL.JoinChat(chatId, userId);
        }

        public async Task<ActionResultResponse<string>> CopyChatMessagesAsync(CopyChatMessagesRequest request)
        {
            return await _chatBL.CopyChatMessagesAsync(request);
        }

        #endregion

    }
}