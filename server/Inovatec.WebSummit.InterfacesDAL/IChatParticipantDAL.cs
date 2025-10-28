using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IChatParticipantDAL : IBaseDAL<ChatParticipant>
    {
        Task<ChatParticipant?> FindByChatAndUserId(long chatId, long userId);
    }
}
