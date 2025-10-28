using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IChatDAL : IBaseDAL<Chat>
    {
        Task<Chat?> FindPrivateChatByUserIds(List<long> userIds);

        Task<List<long>> GetUserChatIdsAsync(long userId);

        Task<Chat?> GetCompanyChatByNameAsync(string chatName);

        Task<List<Chat>> GetUserChatsAsync(long userId, string name, int skip, int take);

        Task<Chat?> GetChatByIdAsync(long chatId);
    }
}