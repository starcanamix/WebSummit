using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL
{
    internal class MessageDAL : BaseDAL<Message>, IMessageDAL
    {
        public async Task<List<Message>> GetMessagesByChatIdAsync(long chatId, int skip, int take)
        {

            return await _context.Messages
                        .Where(m => m.ChatId == chatId)
                        .OrderByDescending(m => m.Timestamp)
                        .Skip(skip)
                        .Take(take)
                        .Include(m => m.Sender)
                        .ToListAsync();
        }

        public async Task<List<Message>> GetAllMessagesByChatIdAsync(long chatId)
        {

            return await _context.Messages
                        .Where(m => m.ChatId == chatId)
                        .Include(m => m.Sender)
                        .ToListAsync();
        }

        public Task DeleteMessagesByChatIdAsync(long chatId)
        {
            var messages = _context.Messages.Where(m => m.ChatId == chatId);
            _dbSet.RemoveRange(messages);

            return Task.CompletedTask;
        }

        public async Task AddRangeAsync(List<Message> messages)
        {
            await _context.Messages.AddRangeAsync(messages);
        }
    }
}