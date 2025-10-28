using Inovatec.WebSummit.Models.Entity;

namespace Inovatec.WebSummit.InterfacesDAL
{
    public interface IMessageDAL : IBaseDAL<Message>
    {
        Task<List<Message>> GetMessagesByChatIdAsync(long chatId, int skip, int take);

        Task<List<Message>> GetAllMessagesByChatIdAsync(long chatId);
    }
}