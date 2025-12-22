using AutoMapper;
using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.Request.Chat;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Inovatec.WebSummit.BL
{
    public class ChatBL : IChatBL
    {
        #region Injected services

        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChatBL(IUnitOfWorkProvider unitOfWorkProvider, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        #endregion 

        public async Task<ActionResultResponse<string>> LeaveChat(long chatId, long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);
                if (chat == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Chat does not exist"
                        }
                    };
                }

                ChatParticipant? participant = await uow.ChatParticipantDAL.FindByChatAndUserId(chatId, userId);
                if (participant == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string> { "User is not a participant of this chat" }
                    };
                }

                string companyName = "";
                int index = -1;
                if (chat.Name != null)
                {
                    index = chat.Name.IndexOf("+");
                    companyName = index >= 0 ? chat.Name!.Substring(0, index).Trim() : chat.Name;
                }

                if (chat.IsCompany && !string.IsNullOrEmpty(companyName))
                {
                    User? user = await uow.UserDAL.GetUserByIdAsync(userId);
                    if (user != null)
                    {

                        bool isCompanyMember = user.Company == companyName;
                        if (!isCompanyMember)
                            chat.Name = $"{companyName} + {string.Join(", ", chat.Users.Where(u => u.Company != companyName && u.Id != userId).Select(u => $"{u.FirstName} {u.LastName}").ToList())}";
                    }
                }

                await uow.ChatParticipantDAL.DeleteAsync(participant);
                await uow.SaveChangesAsync();

                if (chat.IsCompany && !string.IsNullOrEmpty(companyName))
                {
                    var remainingCompanyUsers = chat.Users
                    .Where(u => u.Company == companyName && u.Id != userId)
                    .ToList();

                    if (remainingCompanyUsers.Count == 0)
                    {
                        chat.Name = null;
                        chat.IsCompany = false;
                    }
                }

                else if (chat.ChatParticipants.Count == 0)
                {
                    await DeleteChatAsync(chat.Id);
                }

                await uow.SaveChangesAsync();

                return new ActionResultResponse<string>
                {
                    Success = true,
                    Data = "User successfully left the chat"
                };
            }
        }

        public async Task<ActionResultResponse<string>> JoinChat(long chatId, long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);
                if (chat == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            $"Chat {chatId} does not exist"
                        }
                    };
                }

                bool alreadyJoined = chat.ChatParticipants.Any(cp => cp.UserId == userId);
                if (alreadyJoined)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string> { "User is already in this chat" }
                    };
                }

                ChatParticipant newParticipant = new ChatParticipant
                {
                    ChatId = chatId,
                    UserId = userId,
                    UnreadMessagesCount = 0
                };

                string companyName = "";
                int index = -1;
                if (chat.Name != null)
                {
                    index = chat.Name.IndexOf("+");
                    companyName = index >= 0 ? chat.Name!.Substring(0, index).Trim(): chat.Name;
                }
                if (chat.IsCompany && !string.IsNullOrEmpty(companyName))
                {
                    User? user = await uow.UserDAL.GetUserByIdAsync(userId);
                    if (user != null)
                    {
                        bool isCompanyMember = user.Company == companyName;
                        if (!isCompanyMember)
                        {
                            if(index == -1 )
                            {
                                return new ActionResultResponse<string>
                                {
                                    Success = false,
                                    Errors = new List<string> { "Cannot add external user to company chat." }
                                };
                            }

                            chat.Name = $"{chat.Name}, {user.FirstName} {user.LastName}";
                        }
                    }
                }

                chat.ChatParticipants.Add(newParticipant);
                await uow.SaveChangesAsync();

                return new ActionResultResponse<string>
                {
                    Success = true,
                    Data = "User successfully added to the chat"
                };
            }
        }

        public async Task<ActionResultResponse<string>> UnreadMessageReceived(long chatId, long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);
                if (chat == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Chat does not exist"
                        }
                    };
                }

                return new ActionResultResponse<string>
                {
                    Success = true,
                };
            }
        }

        public async Task<ActionResultResponse<string>> ResetUnreadMessagesAsync(long chatId, long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                ChatParticipant? chatParticipant = await uow.ChatParticipantDAL.FindByChatAndUserId(chatId, userId);

                if (chatParticipant != null)
                {
                    // Potential stored procedure
                    chatParticipant.UnreadMessagesCount = 0;
                    await uow.SaveChangesAsync();
                }
            }

            return new ActionResultResponse<string>
            {
                Success = true,
            };
        }

        private bool IsCurrentUser(long userId)
        {
            string? userIdString = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!long.TryParse(userIdString, out long tokenUserId))
            {
                throw new Exception("Invalid user ID in token.");
            }

            if (tokenUserId != userId) return false;

            return true;
        }

        public async Task<ActionResultResponse<List<ChatDto>>> GetUserChatsAsync(long userId, string name, int skip, int take)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                if (!IsCurrentUser(userId))
                {
                    return new ActionResultResponse<List<ChatDto>>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Cannot get chats from other users."
                        }
                    };
                }

                var chats = await uow.ChatDAL.GetUserChatsAsync(userId, name, skip, take);

                if (chats == null)
                {
                    return new ActionResultResponse<List<ChatDto>>()
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Error in fetching chats"
                        }
                    };
                }

                List<ChatDto> chatDtos = _mapper.Map<List<ChatDto>>(chats);

                foreach (var chatDto in chatDtos)
                {
                    foreach (var user in chatDto.Users)
                    {
                        var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)user.Id);
                        user.ProfilePicture = file?.ConvertToBase64();
                    }
                }

                return new ActionResultResponse<List<ChatDto>>()
                {
                    Success = true,
                    Data = chatDtos,
                };
            }
        }

        public async Task<ActionResultResponse<List<long>>> GetUserChatIdsAsync(long userId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                if (!IsCurrentUser(userId))
                {
                    return new ActionResultResponse<List<long>>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Cannot get chats from other users."
                        }
                    };
                }

                List<long> chatIds = await uow.ChatDAL.GetUserChatIdsAsync(userId);

                return new ActionResultResponse<List<long>>
                {
                    Success = true,
                    Data = chatIds,
                };
            }
        }

        public async Task<ActionResultResponse<ChatDto>> GetChatByIdAsync(long chatId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);
                if (chat == null)
                {
                    return new ActionResultResponse<ChatDto>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Chat does not exist"
                        }
                    };
                }

                if(!chat.ChatParticipants.Any(p => IsCurrentUser(p.UserId)))
                {
                    return new ActionResultResponse<ChatDto>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Cannot get chats from other users."
                        }
                    };
                }

                ChatDto chatDto = _mapper.Map<ChatDto>(chat);


                foreach (var user in chatDto.Users)
                {
                    var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)user.Id);
                    user.ProfilePicture = file?.ConvertToBase64();
                }

                return new ActionResultResponse<ChatDto>
                {
                    Success = true,
                    Data = chatDto,
                };
            }
        }

        public async Task<ActionResultResponse<ChatDto>> CreateChatAsync(List<long> userIds, long? adminId, string? chatName)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                if (userIds.Count < 2)
                {
                    return new ActionResultResponse<ChatDto>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Chat must have at least 2 participants"
                        }
                    };
                }

                bool isGroup = userIds.Count > 2;

                Chat? chat = null;

                if (!isGroup)
                {
                    chat = await uow.ChatDAL.FindPrivateChatByUserIds(userIds);
                    if (chat != null)
                    {
                        ChatDto chatDto = _mapper.Map<ChatDto>(chat);

                        foreach (var userDto in chatDto.Users)
                        {
                            var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)userDto.Id);
                            userDto.ProfilePicture = file?.ConvertToBase64();
                        }

                        return new ActionResultResponse<ChatDto>
                        {
                            Success = true,
                            Data = chatDto
                        };
                    }

                }

                List<ChatParticipant> participants = new();
                foreach (var id in userIds)
                {
                    User? user = await uow.UserDAL.FindByIdAsync(id);
                    if (user == null) continue;

                    participants.Add(new ChatParticipant
                    {
                        UserId = user.Id,
                        User = user
                    });
                }

                chat = new Chat
                {
                    IsGroup = isGroup,
                    Name = string.IsNullOrEmpty(chatName) ? null : chatName,
                    AdminId = isGroup ? adminId : null,
                    ChatParticipants = participants,
                    CreatedOn = DateTime.UtcNow,
                };

                await uow.ChatDAL.InsertAsync(chat);
                await uow.SaveChangesAsync();

                ChatDto result = _mapper.Map<ChatDto>(chat);

                foreach (var userDto in result.Users)
                {
                    var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)userDto.Id);
                    userDto.ProfilePicture = file?.ConvertToBase64();
                }

                return new ActionResultResponse<ChatDto>
                {
                    Success = true,
                    Data = result,
                };
            }
        }

        public async Task<ActionResultResponse<ChatDto>> CreateCompanyChatAsync(CreateChatRequest request)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                User? creator = await uow.UserDAL.FindByIdAsync(request.CreatorId);
                if (creator == null)
                {
                    return new ActionResultResponse<ChatDto>
                    {
                        Success = false,
                        Errors = new List<string> { "Invalid request." }
                    };
                }

                List<User> companyUsers = await uow.UserDAL.GetUsersByCompanyNameAsync(request.Company, null);
                if (companyUsers.Count == 0)
                {
                    return new ActionResultResponse<ChatDto>
                    {
                        Success = false,
                        Errors = new List<string> { "No users found for the specified company." }
                    };
                }

                List<ChatParticipant> participants = new();

                foreach (var user in companyUsers)
                {
                    participants.Add(new ChatParticipant
                    {
                        UserId = user.Id,
                        User = user
                    });
                }

                string chatName;

                if (creator.Company == request.Company) chatName = request.Company;

                else
                {
                    chatName = $"{request.Company} + {creator.FirstName} {creator.LastName}";

                    participants.Add(new ChatParticipant
                    {
                        UserId = creator.Id,
                        User = creator
                    });
                }

                Chat? chat = await uow.ChatDAL.GetCompanyChatByNameAsync(chatName);
                if(chat != null)
                {

                    ChatDto chatDto = _mapper.Map<ChatDto>(chat);

                    foreach (var userDto in chatDto.Users)
                    {
                        var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)userDto.Id);
                        userDto.ProfilePicture = file?.ConvertToBase64();
                    }

                    return new ActionResultResponse<ChatDto>
                    {
                        Success = true,
                        Data = chatDto,
                    };


                }

                chat = new Chat
                {
                    IsGroup = true,
                    IsCompany = true,
                    Name = chatName,
                    CreatedOn = DateTime.UtcNow,
                    ChatParticipants = participants,
                    AdminId = request.CreatorId,
                };

                await uow.ChatDAL.InsertAsync(chat);
                await uow.SaveChangesAsync();

                ChatDto result = _mapper.Map<ChatDto>(chat);

                foreach (var userDto in result.Users)
                {
                    var file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)userDto.Id);
                    userDto.ProfilePicture = file?.ConvertToBase64();
                }

                return new ActionResultResponse<ChatDto>
                {
                    Success = true,
                    Data = result
                };
            }
        }

        public async Task<ActionResultResponse<string>> DeleteChatAsync(long chatId)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);

                if (chat == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Chat does not exist"
                        },
                    };
                }

                chat.LastMessageId = null;
                uow.ChatDAL.UpdateSpecificProperties(chat, c => c.LastMessageId);
                await uow.SaveChangesAsync();

                chat.ChatParticipants.Clear();
                await uow.ChatDAL.DeleteAsync(chatId);
                await uow.SaveChangesAsync();
                return new ActionResultResponse<string>
                {
                    Success = true,
                    Data = "Chat deleted successfully",
                };
            }
        }

        public async Task<ActionResultResponse<string>> RenameGroupChat(long chatId, string chatName)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.FindByIdAsync(chatId);
                if (chat == null)
                {
                    return new ActionResultResponse<string>()
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Chat does not exist"
                        },
                    };
                }

                chat.Name = chatName;
                await uow.SaveChangesAsync();

                return new ActionResultResponse<string>()
                {
                    Success = true,
                    Data = "Chat renamed successfully"
                };
            }
        }

        public async Task<ActionResultResponse<List<MessageDto>>> GetChatMessages(long chatId, int skip, int take)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                List<Message> messages = await uow.MessageDAL.GetMessagesByChatIdAsync(chatId, skip, take);

                if (!messages.Any())
                    return new ActionResultResponse<List<MessageDto>>
                    {
                        Success = true,
                        Data = new List<MessageDto>(),
                    };

                List<long> userIds = messages.Select(m => m.SenderId).Distinct().ToList();
                List<User> users = await uow.UserDAL.GetUsersByIdsAsync(userIds);
                var files = await uow.FileStorageDAL.GetFilesByUserIdsAsync(userIds);

                List<MessageDto> messageDtos = _mapper.Map<List<MessageDto>>(messages);

                foreach (var dto in messageDtos)
                {
                    var file = files.FirstOrDefault(f => f.ObjectTypeId == dto.Sender.Id);
                    dto.Sender.ProfilePicture = file?.ConvertToBase64();
                }

                return new ActionResultResponse<List<MessageDto>>()
                {
                    Success = true,
                    Data = messageDtos
                };
            }
        }

        public async Task<ActionResultResponse<MessageDto>> SaveMessage(long chatId, long senderId, string content)
        {
            using (var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat = await uow.ChatDAL.GetChatByIdAsync(chatId);

                if (chat == null)
                {
                    return new ActionResultResponse<MessageDto>()
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Chat does not exist"
                        },
                    };
                }

                Message message = new()
                {
                    ChatId = chatId,
                    SenderId = senderId,
                    Content = content,
                    Timestamp = DateTime.UtcNow
                };

                foreach (User user in chat.Users)
                {
                    if (user.Id != senderId)
                    {
                        ChatParticipant? chatParticipant = await uow.ChatParticipantDAL.FindByChatAndUserId(chat.Id, user.Id);
                        if (chatParticipant != null)
                        {
                            chatParticipant.UnreadMessagesCount++;
                        }
                    }
                }

                await uow.MessageDAL.InsertAsync(message);
                await uow.SaveChangesAsync();

                chat.LastMessageId = message.Id;
                uow.ChatDAL.UpdateSpecificProperties(chat, c => c.LastMessageId);
                await uow.SaveChangesAsync();

                FileStorage? file = await uow.FileStorageDAL.GetFileByTypeAsync(RolesConst.User, (int)senderId);
                MessageDto messageDto = _mapper.Map<MessageDto>(message);
                messageDto.Sender.ProfilePicture = file?.ConvertToBase64();

                return new ActionResultResponse<MessageDto>()
                {
                    Success = true,
                    Data = messageDto,
                };
            }
        }

        public async Task<ActionResultResponse<string>> CopyChatMessagesAsync(CopyChatMessagesRequest request)
        {
            using(var uow = _unitOfWorkProvider.Begin())
            {
                Chat? chat1 = await uow.ChatDAL.GetChatByIdAsync(request.Chat1Id);
                Chat? chat2 = await uow.ChatDAL.GetChatByIdAsync(request.Chat2Id);

                if(chat1 == null || chat2 == null)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string> {
                            "Chat does not exist."
                        },
                    };
                }

                List<Message> messages = await uow.MessageDAL.GetAllMessagesByChatIdAsync(request.Chat1Id);

                List<Message> copiedMessages = messages.Select(m => new Message
                {
                    ChatId = chat2.Id,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    Timestamp = m.Timestamp
                }).ToList();

                copiedMessages = copiedMessages.OrderBy(m => m.Timestamp).ToList();

                await uow.MessageDAL.InsertMultipleItemsAsync(copiedMessages);
                await uow.SaveChangesAsync();

                Message? lastMessage = copiedMessages.LastOrDefault();

                if (lastMessage != null)
                {
                    chat2.LastMessageId = lastMessage.Id;
                    chat2.LastMessage = lastMessage;
                    await uow.SaveChangesAsync();
                }


                return new ActionResultResponse<string>
                {
                    Success = true,
                    Data = $"{copiedMessages.Count} messages copied from Chat {chat1.Id} to Chat {chat2.Id}."
                };
            }
        }

    }
}