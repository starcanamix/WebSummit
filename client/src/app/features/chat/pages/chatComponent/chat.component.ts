import { ChatConstants } from './../../../../shared/constants/chat.constants';
import { ChatService } from './../../../../shared/services/chatService/chat.service';
import { ChatParticipant } from './../../../../shared/models/chatParticipant.model';
import { UserService } from './../../../../shared/services/userService/user.service';
import { ChatHubService } from './../../../../shared/services/chatHubService/chat-hub.service';
import { LoaderService } from './../../../../shared/services/loaderService/loader.service';
import {
    Component,
    DestroyRef,
    ElementRef,
    inject,
    OnInit,
    signal,
    ViewChild,
    WritableSignal,
} from '@angular/core';
import { Message } from '../../../../shared/models/message.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { FormControl } from '@angular/forms';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { Chat } from '../../../../shared/models/chat.model';
import { User } from '../../../../shared/models/user.model';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { CreateChatComponent } from '../../components/createChatComponent/createChat.component';
import { RenameChatComponent } from '../../components/renameChat/renameChat.component';
import { ChatMembersComponent } from '../../components/chatMembers/chatMembers.component';
import { AddMembersComponent } from '../../components/addMembers/addMembers.component';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
    selector: 'app-chat',
    imports: [SharedImportsModule],
    templateUrl: './chat.component.html',
    styleUrl: './chat.component.scss',
})
export class ChatComponent implements OnInit {
    @ViewChild('messagesContainer', { static: false })
    messagesContainer!: ElementRef<HTMLDivElement>;
    @ViewChild('chatsContainer', { static: false }) chatsContainer!: ElementRef<HTMLDivElement>;

    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly route: ActivatedRoute = inject(ActivatedRoute);
    private readonly dialog: MatDialog = inject(MatDialog);
    private readonly chatService: ChatService = inject(ChatService);
    private readonly chatHubService: ChatHubService = inject(ChatHubService);
    private readonly destroyRef: DestroyRef = inject(DestroyRef);

    usersTyping: WritableSignal<User[]> = signal<User[]>([]);
    isLoading: WritableSignal<boolean> = signal<boolean>(false);
    isLoadingChats: WritableSignal<boolean> = signal<boolean>(false);
    searchFieldToggled: WritableSignal<boolean> = signal<boolean>(false);
    chats: WritableSignal<Chat[]> = signal<Chat[]>([]);
    selectedChat: WritableSignal<Chat | null> = signal<Chat | null>(null);
    messages: WritableSignal<Message[]> = signal([]);
    chatNameFilter: WritableSignal<string> = signal<string>('');
    chatMenuVisible: WritableSignal<boolean> = signal<boolean>(true);

    protected newMessage!: FormControl<string | null>;
    protected currentUserId!: number;
    protected typingTimeouts!: Map<number, any>;
    protected allMessagesLoaded!: boolean;
    protected allChatsLoaded!: boolean;
    protected shouldScrollToBottomMessages!: boolean;
    protected shouldScrollToBottomIfNearBottom!: boolean;
    protected shouldResetScroll!: boolean;
    protected typing!: boolean;
    protected prevMessagesHeight!: number;
    protected prevChatsHeight!: number;

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    messageReceivedListener = (message: Message) => {
        const existingChat = this.chats().findIndex((c) => c.id === message.chatId) != -1;

        if (!existingChat) {
            this.chatService.getChatById(message.chatId).subscribe((res) => {
                if (res.success) {
                    const newChat = res.data;
                    if (newChat) {
                        newChat.lastMessage = message;
                        this.chats.update((chats) => [newChat, ...chats]);
                    }
                }
            });
        } else {
            this.chats.update((chats) =>
                chats.map((chat) =>
                    chat.id === message.chatId ? { ...chat, lastMessage: message } : chat
                )
            );

            this.sortChats();
        }

        if (message.chatId === this.selectedChat()?.id) {
            this.chatService.resetUnreadMessages(message.chatId, this.currentUserId).subscribe();
            this.selectedChat.update((chat) => (chat ? { ...chat, lastMessage: message } : chat));
            this.messages.set([...this.messages(), message]);
            this.shouldScrollToBottomIfNearBottom = true;
            this.usersTyping.update((current) => current.filter((u) => u.id !== message.sender.id));
            clearTimeout(this.typingTimeouts.get(message.sender.id));
        } else if (message.sender.id != this.currentUserId) {
            this.chats.update((chats) =>
                chats.map((chat) => {
                    if (chat.id == message.chatId) {
                        return {
                            ...chat,
                            participants: chat.participants.map((p) =>
                                p.userId == this.currentUserId
                                    ? {
                                          ...p,
                                          unreadMessagesCount: p.unreadMessagesCount + 1,
                                      }
                                    : p
                            ),
                        };
                    }

                    return chat;
                })
            );
        }
    };

    userAddedListener = (chatId: number, userId: number) => {
        const chatExists = this.chats().findIndex((c) => c.id === chatId) != -1;
        if (!chatExists && userId != this.currentUserId) return;
        this.chatService.getChatById(chatId).subscribe((res) => {
            if (res.success && res.data) {
                const chat = res.data;
                if (chatExists && chat.isGroup && this.currentUserId != userId) {
                    this.chats.update((chats) =>
                        chats.map((c) =>
                            c.id == chatId ? { ...c, name: this.getChatName(chat) } : c
                        )
                    );
                    if (this.selectedChat()?.id == chatId)
                        this.selectedChat.set({
                            ...this.selectedChat()!,
                            name: this.getChatName(chat),
                        });
                }
                if (chatExists && userId != this.currentUserId) {
                    this.addUser(chatId, userId);
                } else if (!chatExists && chat.isGroup) {
                    this.chats.update((chats) => [res.data!, ...chats]);
                }
            }
        });

        this.sortChats();
    };

    userRemovedListener = (chatId: number, userId: number) => {
        const chatExists = this.chats().findIndex((c) => c.id === chatId) != -1;
        if (!chatExists && userId != this.currentUserId) return;
        this.chatService.getChatById(chatId).subscribe((res) => {
            if (res.success && res.data) {
                const chat = res.data;
                if (chatExists && chat.isGroup && this.currentUserId != userId) {
                    this.chats.update((chats) =>
                        chats.map((c) =>
                            c.id == chatId
                                ? {
                                      ...c,
                                      name: this.getChatName(chat),
                                      isCompany: chat.isCompany,
                                  }
                                : c
                        )
                    );
                    if (this.selectedChat()?.id == chatId)
                        this.selectedChat.set({
                            ...this.selectedChat()!,
                            name: this.getChatName(chat),
                            isCompany: chat.isCompany,
                        });
                }
                if (chatExists && userId != this.currentUserId) {
                    this.removeUser(chatId, userId);
                } else if (chatExists && userId == this.currentUserId) {
                    this.chats.update((chats) => chats.filter((c) => c.id != chatId));
                    if (this.selectedChat()?.id == chatId) this.selectedChat.set(null);
                }
            }
        });

        this.sortChats();
    };

    chatCreatedListener = (chatId: number, creatorId: number) => {

        this.chatService.getChatById(chatId).subscribe((res) => {
            if (res.success && res.data) {
                const chat = res.data;
                if ((!chat.isGroup && this.currentUserId != creatorId)) return;
                if (this.chats().findIndex((c) => c.id == chat.id) == -1) {
                    this.chats.update((chats) => [chat, ...chats]);
                }
                if (this.chats().findIndex((c) => c.id == chat.id) == -1) {
                    this.chats.update((chats) => [chat, ...chats]);
                }

                if ((chat.isGroup && !chat.isCompany && chat.adminId == this.currentUserId) || !chat.isGroup || (chat.isCompany && creatorId == this.currentUserId)) {
                    this.selectChat(chat);
                }
            }
        });

        this.sortChats();
    };

    chatRenamedListener = (chatId: number, chatName: string) => {
        const existingChat = this.chats().findIndex((c) => c.id === chatId);
        if (existingChat == -1) return;
        this.chats.update((chats) =>
            chats.map((c) => (c.id == chatId ? { ...c, name: chatName } : c))
        );

        if (this.selectedChat() && this.selectedChat()!.id == chatId) {
            this.selectedChat.update((chat) => ({
                ...chat!,
                name: chatName,
            }));
        }
    };

    userTypingListener = (userId: number, chatId: number) => {
        if (this.selectedChat()?.id != chatId) return;

        const user: User | undefined = this.selectedChat()?.users.find((u) => u.id === userId);
        if (!user) return;

        const currentTyping: User[] = [...this.usersTyping()];
        if (!currentTyping.some((u) => u.id === userId)) {
            this.usersTyping.set([...currentTyping, user]);
        }

        if (this.typingTimeouts.has(userId)) {
            clearTimeout(this.typingTimeouts.get(userId));
        }

        const timeoutId = setTimeout(() => {
            this.usersTyping.update((current) => current.filter((u) => u.id !== userId));
            this.typingTimeouts.delete(userId);
        }, ChatConstants.typingInterval);

        this.typingTimeouts.set(userId, timeoutId);
    };

    loadListeners() {
        this.chatHubService.onMessageReceived(this.messageReceivedListener);
        this.chatHubService.onUserAdded(this.userAddedListener);
        this.chatHubService.onUserRemoved(this.userRemovedListener);
        this.chatHubService.onChatCreated(this.chatCreatedListener);
        this.chatHubService.onChatRenamed(this.chatRenamedListener);
        this.chatHubService.onUserTyping(this.userTypingListener);
    }

    destroyListeners() {
        this.chatHubService.offMessageReceived(this.messageReceivedListener);
        this.chatHubService.offUserAdded(this.userAddedListener);
        this.chatHubService.offUserRemoved(this.userRemovedListener);
        this.chatHubService.offChatCreated(this.chatCreatedListener);
        this.chatHubService.offChatRenamed(this.chatRenamedListener);
        this.chatHubService.offUserTyping(this.userTypingListener);
    }

    ngOnInit(): void {
        this.newMessage = new FormControl<string>('');
        this.currentUserId = this.localStorageService.getUserId();
        this.typingTimeouts = new Map<number, any>();
        this.allMessagesLoaded = false;
        this.allChatsLoaded = false;
        this.shouldScrollToBottomMessages = false;
        this.shouldScrollToBottomIfNearBottom = false;
        this.shouldResetScroll = false;
        this.typing = false;
        this.prevMessagesHeight = ChatConstants.prevMessagesHeight;
        this.prevChatsHeight = ChatConstants.prevChatsHeight;

        this.chatHubService
            .waitForConnection()
            .then(() => {
                this.chatService
                    .getUserChatIds(this.localStorageService.getUserId())
                    .subscribe((res) => {
                        if (res.success) {
                            const chatIds = res.data;
                            chatIds!.forEach((id) => {
                                this.chatHubService.joinChat(
                                    id,
                                    this.localStorageService.getUserId()
                                );
                            });
                        }
                    });

                this.loadChats()
                .then(() => {
                    this.route.queryParams.pipe(takeUntilDestroyed(this.destroyRef))
                    .subscribe((params) => {
                        const selectedChatId = Number(params['selectedChatId']);
                        if (selectedChatId) {
                            this.fetchChat(selectedChatId);
                        }
                    })
                })
                .catch((err: string) => console.error(err));



                this.loadListeners();
            })
            .catch((err) => console.error(err));
    }

    fetchChat(chatId: number): void {
        console.log(chatId);

        this.chatService.getChatById(chatId).subscribe((res) => {
            if (res.success && res.data) {
                const chat = res.data;
                if (this.chats().findIndex((c) => c.id == chat.id) == -1) {
                    this.chats.update((chats) => [chat, ...chats]);
                }
                this.selectChat(chat);
            } else {
                console.log(res.errors[0]);

            }
        });

        this.sortChats();
    };

    toggleChatMenu(): void {
        this.chatMenuVisible.update((prev) => !prev);
    }

    async leaveChat(chat: Chat) {
        this.isLoading.set(true);

        try {
            const res = await firstValueFrom(
                this.chatService.removeParticipantFromChat(chat.id, this.currentUserId)
            );

            if (res.success) {
                await this.chatHubService.userRemoved(chat.id, this.currentUserId);
                await this.chatHubService.leaveChat(chat.id, this.currentUserId);
                if (chat.adminId == this.currentUserId && chat.users.length == 1) {
                    this.chats.update((chats) => chats.filter((c) => c.id != chat.id));
                    if (this.selectedChat()?.id == chat.id) this.selectedChat.set(null);
                }
            }
        } catch (error) {
            console.error(error);
        } finally {
            this.isLoading.set(false);
        }
    }

    ngAfterViewChecked(): void {
        if (this.shouldScrollToBottomMessages) {
            this.scrollToBottom(this.messagesContainer);
            this.shouldScrollToBottomMessages = false;
        }

        if (this.shouldResetScroll) {
            this.resetScroll(this.messagesContainer);
            this.shouldResetScroll = false;
        }

        if (this.shouldScrollToBottomIfNearBottom) {
            this.scrollToBottomIfNearBottom();
            this.shouldScrollToBottomIfNearBottom = false;
        }
    }

    resetScroll(ref: ElementRef<HTMLDivElement>) {
        if (!ref) return;
        const container = ref.nativeElement;
        if (ref == this.messagesContainer) {
            const newHeight = container.scrollHeight;
            container.scrollTop = newHeight - this.prevMessagesHeight;
        } else {
            container.scrollTop = this.prevChatsHeight;
        }
    }

    scrollToBottom(ref: ElementRef<HTMLDivElement>) {
        if (!ref) return;
        const container = ref.nativeElement;
        container.scrollTop = container.scrollHeight;
    }

    scrollToTop(ref: ElementRef<HTMLDivElement>) {
        if (!ref) return;
        const container = ref.nativeElement;
        container.scrollTop = container.scrollHeight;
    }

    scrollToBottomIfNearBottom() {
        const container = this.messagesContainer.nativeElement;
        if (!container) return;

        const isNearBottom =
            container.scrollHeight - container.scrollTop - container.clientHeight < 200;
        if (isNearBottom) this.scrollToBottom(this.messagesContainer);
    }

    onMessagesScroll(): void {
        const container = this.messagesContainer?.nativeElement;
        if (!container || this.isLoading() || this.allMessagesLoaded) return;

        if (container.scrollTop === 0) {
            this.loadMessages(this.selectedChat()!.id, true)
                .then(() => {
                    this.prevMessagesHeight = container.scrollHeight;
                    this.shouldResetScroll = true;
                })
                .catch((err: string) => console.error(err));
        }
    }

    onChatsScroll(): void {
        const container = this.chatsContainer?.nativeElement;
        if (!container || this.isLoading() || this.allChatsLoaded) return;

        if (container.scrollTop >= container.scrollHeight - container.clientHeight - 5) {
            this.loadChats(true)
                .then(() => {
                    this.prevChatsHeight = container.scrollHeight;
                    this.shouldResetScroll = true;
                })
                .catch((err: string) => console.error(err));
        }
    }

    getChatsUnreadMessages(chat: Chat): number {
        return chat.participants.find((p) => p.userId == this.currentUserId)!.unreadMessagesCount;
    }

    private addUser(chatId: number, userId: number): void {
        this.userService.getUserById(userId).subscribe((res) => {
            if (res.success && res.data) {
                const user = res.data!;
                const participant: ChatParticipant = {
                    chatId: chatId,
                    userId: user.id,
                    unreadMessagesCount: 0,
                };
                this.chats.update((chats) =>
                    chats.map((chat) => {
                        if (chat.id === chatId) {
                            const newChat = {
                                ...chat,
                                users: [...chat.users, user],
                                participants: [...chat.participants, participant],
                            };

                            if (this.selectedChat() && this.selectedChat()?.id == chatId) {
                                this.selectedChat.set(newChat);
                            }

                            return newChat;
                        }

                        return chat;
                    })
                );
            }
        });
    }

    private removeUser(chatId: number, userId: number) {
        this.userService.getUserById(userId).subscribe((res) => {
            if (res.success && res.data) {
                this.chats.update((chats) =>
                    chats.map((chat) => {
                        if (chat.id === chatId) {
                            if (this.selectedChat() && this.selectedChat()?.id == chatId) {
                                this.selectedChat.set({
                                    ...this.selectedChat()!,
                                    users: this.selectedChat()!.users.filter((u) => u.id != userId),
                                    participants: this.selectedChat()!.participants.filter(
                                        (p) => p.userId != userId
                                    ),
                                });
                            }

                            return {
                                ...chat,
                                users: chat.users.filter((u) => u.id != userId),
                                participants: chat.participants.filter((p) => p.userId != userId),
                            };
                        }

                        return chat;
                    })
                );
            }
        });
    }

    startedTyping() {
        const chat = this.selectedChat();
        if (!chat) return;

        if (!this.typing) {
            this.typing = true;
            this.chatHubService.sendTyping(chat.id, this.currentUserId);

            setTimeout(() => {
                this.typing = false;
            }, ChatConstants.typingStopDelay);
        }
    }

    getChatName(chat: Chat): string {
        if (chat.isGroup) {
            if (chat.name) return chat.name;
            else return chat.users.map((user) => `${user.firstName} ${user.lastName}`).join(', ');
        }

        return this.createFullName(
            this.currentUserId == chat.users[0].id ? chat.users[1] : chat.users[0]
        );
    }

    createFullName(user: User): string {
        return user.firstName + ' ' + user.lastName;
    }

    sortChats(): void {
        this.chats.update((chats) =>
            chats.sort((a, b) => {
                const aTime =
                    a.lastMessage?.timestamp && a.lastMessage.timestamp > a.createdOn
                        ? a.lastMessage.timestamp
                        : a.createdOn;

                const bTime =
                    b.lastMessage?.timestamp && b.lastMessage.timestamp > b.createdOn
                        ? b.lastMessage.timestamp
                        : b.createdOn;

                return new Date(bTime).getTime() - new Date(aTime).getTime();
            })
        );
    }

    getOtherParticipant(chat: Chat): User {
        const index = chat.users.findIndex((u) => u.id != this.currentUserId);
        return chat.users[index];
    }

    filterChats() {
        this.loadChats(false);
    }

    clearFilter() {
        this.chatNameFilter.set('');
        this.loadChats(false);
    }

    async loadChats(append: boolean = false): Promise<void> {
        if (this.allChatsLoaded || this.isLoadingChats()) {
            return;
        }

        if(this.chats().length == 0) this.isLoading.set(true);
        else this.isLoadingChats.set(true);

        const skip = append ? this.chats().length : 0;
        const take = ChatConstants.chatsTake;
        const chatName = this.chatNameFilter();

        const res = await firstValueFrom(
            this.chatService.getUserChats(this.currentUserId, chatName, skip, take)
        );
        if (!res.success) {
            throw new Error('Failed to load chats');
        }

        const incoming = res.data ? res.data.reverse() : [];

        if (!append) {
            this.chats.set([...incoming]);
        } else {
            this.chats.set([...incoming, ...this.chats()]);
        }

        this.allChatsLoaded = incoming.length < take;

        this.sortChats();

        this.isLoadingChats.set(false);
        if(!this.selectedChat())this.isLoading.set(false);
    }

    async loadMessages(chatId: number, append: boolean = false): Promise<void> {
        if (this.allMessagesLoaded && append) {
            return;
        }

        const skip = append ? this.messages().length : 0;
        const take = ChatConstants.messagesTake;

        const res = await firstValueFrom(this.chatService.getMessages(chatId, skip, take));

        if (!res.success) {
            throw new Error('Failed to load messages');
        }

        const incoming = res.data ? res.data.reverse() : [];

        if (!append) {
            this.messages.set([...incoming]);
        } else {
            this.messages.set([...incoming, ...this.messages()]);
        }

        this.allMessagesLoaded = incoming.length < take;
    }

    async selectChat(chat: Chat | null): Promise<void> {
        if (chat && chat.id != this.selectedChat()?.id) {
            this.isLoading.set(true);
            this.newMessage.setValue('');
            this.allMessagesLoaded = false;
            this.selectedChat.set(chat);
            this.chatService.resetUnreadMessages(chat.id, this.currentUserId).subscribe((res) => {
                if (res.success) {
                    this.chats.update((chats) =>
                        chats.map((c) => {
                            if (c.id == chat.id) {
                                return {
                                    ...c,
                                    participants: c.participants.map((p) =>
                                        p.userId == this.currentUserId
                                            ? { ...p, unreadMessagesCount: 0 }
                                            : p
                                    ),
                                };
                            }

                            return c;
                        })
                    );
                }
            });
            await this.loadMessages(this.selectedChat()!.id, false);
            try {
                this.shouldScrollToBottomMessages = true;
                this.isLoading.set(false);
            } catch (err) {
                console.error(err);
            }
        }
    }

    sendMessage(): void {
        if (!this.selectedChat() || this.newMessage.value == null || !this.newMessage.value.trim())
            return;

        this.chatHubService.sendMessage(
            this.selectedChat()!.id,
            this.currentUserId,
            this.newMessage.value
        );
        this.newMessage.setValue('');
    }

    getProfilePicture(profilePicture: string | null): string {
        return profilePicture ? profilePicture : 'assets/images/profile-placeholder.jpg';
    }

    isDifferentSender(message: Message, i: number): boolean {
        return (
            message.sender.id != this.currentUserId &&
            (i === 0 || this.messages()[i - 1].sender.id !== message.sender.id)
        );
    }

    onCreateChat() {
        this.dialog
            .open(CreateChatComponent)
            .afterClosed()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe((res: Chat) => {
                if (res) {
                    this.chatHubService.chatCreated(res.id, this.currentUserId);
                }
            });
    }

    onAddMembers() {
        this.dialog
            .open(AddMembersComponent, {
                data: {
                    selectedChat: this.selectedChat(),
                },
            })
            .afterClosed()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe((res) => {
                if (res) {
                    this.chatHubService.chatCreated(res.id, this.currentUserId);
                }
            });
    }

    renameChat() {
        this.dialog
            .open(RenameChatComponent)
            .afterClosed()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe((res) => {
                const newName = res;
                if (newName) {
                    this.chatService
                        .renameChat(this.selectedChat()!.id, newName)
                        .subscribe((res) => {
                            if (res.success) {
                                this.chatHubService.chatRenamed(this.selectedChat()!.id, newName);
                            }
                        });
                }
            });
    }

    showMembers(): void {
        this.dialog.open(ChatMembersComponent, {
            data: {
                selectedChat: this.selectedChat(),
            },
        });
    }

    canLeaveChat(): boolean {
        return (
            this.selectedChat()?.adminId != this.currentUserId ||
            (this.selectedChat()?.adminId == this.currentUserId &&
                this.selectedChat()?.participants.length == 1)
        );
    }

    toggleSearch() {
        this.searchFieldToggled.update((p) => !p);
    }

    onEnter(event: Event): void {
        const keyboardEvent = event as KeyboardEvent;
        if (keyboardEvent.shiftKey) return;
        event.preventDefault();
        this.sendMessage();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.destroyListeners();
    }
}
