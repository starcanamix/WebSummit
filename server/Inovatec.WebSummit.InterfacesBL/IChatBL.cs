using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Request.Chat;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IChatBL
    {
        Task<ActionResultResponse<List<ChatDto>>> GetUserChatsAsync(long userId, string name, int skip, int take);
        Task<ActionResultResponse<List<long>>> GetUserChatIdsAsync(long userId);
        Task<ActionResultResponse<ChatDto>> GetChatByIdAsync(long chatId);
        Task<ActionResultResponse<ChatDto>> CreateChatAsync(List<long> userIds, long? adminId, string? chatName);
        Task<ActionResultResponse<ChatDto>> CreateCompanyChatAsync(CreateChatRequest request);
        Task<ActionResultResponse<string>> DeleteChatAsync(long chatId);
        Task<ActionResultResponse<List<MessageDto>>> GetChatMessages(long chatId, int skip, int take);
        Task<ActionResultResponse<MessageDto>> SaveMessage(long chatId, long senderId, string content);
        Task<ActionResultResponse<string>> RenameGroupChat(long chatId, string chatName);
        Task<ActionResultResponse<string>> ResetUnreadMessagesAsync(long chatId, long userId);
        Task<ActionResultResponse<string>> UnreadMessageReceived(long chatId, long userId);
        Task<ActionResultResponse<string>> LeaveChat(long chatId, long userId);
        Task<ActionResultResponse<string>> JoinChat(long chatId, long userId);
        Task<ActionResultResponse<string>> CopyChatMessagesAsync(CopyChatMessagesRequest request);

    }
}