using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class ChatParticipantDAL: BaseDAL<ChatParticipant>, IChatParticipantDAL
    {
        public async Task<ChatParticipant?> FindByChatAndUserId(long chatId, long userId)
        {
            return await _context.ChatParticipants
                .FirstOrDefaultAsync(cp => cp.UserId == userId && cp.ChatId == chatId);
        }
    }
}
