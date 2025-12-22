using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    public class ChatDAL : BaseDAL<Chat>, IChatDAL
    {
        public async Task<Chat?> FindPrivateChatByUserIds(List<long> userIds)
        {
            return await _context.Chats
                .Include(c => c.ChatParticipants)
                .ThenInclude(cp => cp.User)
                .Include(c => c.LastMessage)
                .FirstOrDefaultAsync(c =>
                    !c.IsGroup &&
                    c.ChatParticipants.Count == 2 &&
                    c.ChatParticipants.Any(cp => cp.UserId == userIds[0]) &&
                    c.ChatParticipants.Any(cp => cp.UserId == userIds[1])
                );
        }

        public async Task<List<long>> GetUserChatIdsAsync(long userId)
        {
            return await _dbSet
                .Where(c => c.ChatParticipants.Any(cp => cp.UserId == userId))
                .Select(c => c.Id)
                .ToListAsync();
        }

        public async Task<Chat?> GetCompanyChatByNameAsync(string chatName)
        {
            return await _context.Chats
                .Include(c => c.ChatParticipants)
                .ThenInclude(cp => cp.User)
                .Include(c => c.LastMessage)
                .FirstOrDefaultAsync(c =>
                    c.IsCompany &&
                    c.Name == chatName
                );
        }

        public async Task<List<Chat>> GetUserChatsAsync(long userId, string name, int skip, int take)
        {

            name = name?.ToLower() ?? "";

            return await _dbSet
                .Include(c => c.ChatParticipants)
                .ThenInclude(cp => cp.User)
                .Include(c => c.LastMessage)
                .Where(c =>
                    c.ChatParticipants.Any(cp => cp.UserId == userId) &&
                    (
                        string.IsNullOrEmpty(name) ||
                        (!string.IsNullOrEmpty(c.Name) && c.Name.ToLower().Contains(name)) ||
                        (!c.IsGroup && c.ChatParticipants.Any(cp =>
                            cp.UserId != userId &&
                            (cp.User.FirstName + " " + cp.User.LastName).ToLower().Contains(name)
                        )) ||
                        (c.IsGroup && string.IsNullOrEmpty(c.Name) && c.ChatParticipants.Any(cp =>
                            (cp.User.FirstName + " " + cp.User.LastName).ToLower().Contains(name)
                        ))
                    )
                )
                .OrderByDescending(c => c.LastMessage != null && c.LastMessage.Timestamp > c.CreatedOn ? c.LastMessage.Timestamp : c.CreatedOn)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<Chat?> GetChatByIdAsync(long chatId)
        {
            return await _dbSet
                .Include(c => c.ChatParticipants)
                .ThenInclude(cp => cp.User)
                .Include(c => c.LastMessage)
                .FirstOrDefaultAsync(c => c.Id == chatId);
        }

        public void MarkLastMessageIdAsModified(Chat chat)
        {
            _dbSet.Attach(chat);
            _dbSet.Entry(chat).Property(c => c.LastMessageId).IsModified = true;
        }

        public async Task UpdateLastMessageAsync(Chat chat, long messageId)
        {
            chat.LastMessageId = messageId;
            await _context.SaveChangesAsync();
        }
    }
}