using Inovatec.WebSummit.InterfacesUI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace Inovatec.WebSummit.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        #region Injected services

        private readonly IChatUI _chatUI;
        private static readonly ConcurrentDictionary<long, HashSet<string>> _userConnections = new();

        public ChatHub(IChatUI chatUI)
        {
            _chatUI = chatUI;
        }

        #endregion

        public override Task OnConnectedAsync()
        {
            var userIdClaim = Context.User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long userId))
            {
                _userConnections.AddOrUpdate(userId,
                    _ => new HashSet<string> { Context.ConnectionId },
                    (_, existingConnections) =>
                    {
                        if (existingConnections.Count < 10)
                        {
                            existingConnections.Add(Context.ConnectionId);
                        }
                        return existingConnections;
                });
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            var userIdClaim = Context.User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long userId))
            {
                if (_userConnections.TryGetValue(userId, out var connections))
                {
                    connections.Remove(Context.ConnectionId);

                    if (connections.Count == 0)
                    {
                        _userConnections.TryRemove(userId, out _);
                    }
                }
            }

            return base.OnDisconnectedAsync(exception);
        }

        public async Task JoinChat(long chatId, long userId)
        {
            if (_userConnections.TryGetValue(userId, out var connectionIds))
            {
                foreach (var connectionId in connectionIds)
                {
                    await Groups.AddToGroupAsync(connectionId, chatId.ToString());
                }
            }
        }

        public async Task SendMessage(long chatId, long senderId, string content)
        {
            var res = await _chatUI.SaveMessage(chatId, senderId, content);
            if (res.Success && res.Data != null)
            {
                await Clients.Group(chatId.ToString()).SendAsync("MessageReceived", res.Data);
            }
        }

        public async Task LeaveChat(long chatId, long userId)
        {
            if (_userConnections.TryGetValue(userId, out var connectionIds))
            {
                foreach (var connectionId in connectionIds)
                {
                    await Groups.RemoveFromGroupAsync(connectionId, chatId.ToString());
                }
            }
        }

        public async Task Typing(long chatId, long userId)
        {
            if (_userConnections.TryGetValue(userId, out var userConnectionIds))
            {
                await Clients.GroupExcept(chatId.ToString(), userConnectionIds.ToArray()).SendAsync("UserTyping", userId, chatId);
            }
        }

        public async Task AddUsersToGroup(long chatId, List<long> userIds)
        {
            foreach (long id in userIds)
            {
                if (_userConnections.TryGetValue(id, out var connectionIds))
                {
                    foreach (var connectionId in connectionIds)
                    {
                        await Groups.AddToGroupAsync(connectionId, chatId.ToString());
                    }
                }
            }
        }

        public async Task AddUser(long chatId, long userId)
        {
            await Clients.Group(chatId.ToString()).SendAsync("UserAdded", chatId, userId);
        }

        public async Task RemoveUser(long chatId, long userId)
        {
            await Clients.Group(chatId.ToString()).SendAsync("UserRemoved", chatId, userId);
        }

        public async Task RenameChat(long chatId, string chatName)
        {
            await Clients.Group(chatId.ToString()).SendAsync("ChatRenamed", chatId, chatName);
        }

        public async Task CreateChat(long chatId, long creatorId)
        {
            await Clients.Group(chatId.ToString()).SendAsync("ChatCreated", chatId, creatorId);
        }

    }
}