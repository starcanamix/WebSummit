import {
    HostListener,
    ViewChild,
    WritableSignal,
} from '@angular/core';
import { Component, DestroyRef, inject, OnInit, Signal, signal } from '@angular/core';
import { NavigationService } from '../../../../core/services/navigation.service';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { UserService } from '../../../../shared/services/userService/user.service';
import { UserProfile } from '../../../../shared/models/userProfile.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { AuthService } from '../../../../shared/services/authService/auth.service';
import { TranslateMenuComponent } from '../../../../shared/components/translateMenu/translateMenu.component';
import { NotificationService } from '../../../../shared/services/notificationService/notification.service';
import { Response } from '../../../../shared/models/response.model';
import { NotificationDTO } from '../../../../shared/models/notificationDTO';
import { environment } from '../../../../../environments/environment';
import { MatMenuTrigger } from '@angular/material/menu';
import { NotificationConstants } from '../../../../shared/constants/notifications.constants';
import { ChatHubService } from '../../../../shared/services/chatHubService/chat-hub.service';
import { Message } from '../../../../shared/models/message.model';
import { ChatService } from '../../../../shared/services/chatService/chat.service';
import { Chat } from '../../../../shared/models/chat.model';
import { AddNotificationDTO } from '../../../../shared/models/addNotificationDTO';
import { NotificationType } from '../../../../shared/enums/notificationType.enum';
import { ActivatedRoute } from '@angular/router';

@Component({
    selector: 'app-header',
    imports: [SharedImportsModule, TranslateMenuComponent],
    templateUrl: './header.component.html',
    styleUrl: './header.component.scss',
})
export class HeaderComponent implements OnInit {
    private readonly navigationService: NavigationService = inject(NavigationService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly authService: AuthService = inject(AuthService);
    private readonly notificationService: NotificationService = inject(NotificationService);
    public notifsReady: WritableSignal<boolean> = signal(false);
    public isLoading: WritableSignal<boolean> = signal<boolean>(false);
    public allNotificationsLoaded: WritableSignal<boolean> = signal<boolean>(false);
    private chatHubService!: ChatHubService;
    private chatService!: ChatService;
    private destroyRef = inject(DestroyRef);
    private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);

    imageSrc = this.userService.imageSrc;
    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    readonly dateFormat = environment.dateFormats.shortDate;
    readonly timeFormat = environment.dateFormats.time;

    @ViewChild('menuTrigger1') menuTrigger!: MatMenuTrigger;
    @ViewChild('menuTrigger2') menuTrigger2!: MatMenuTrigger;
    @ViewChild('menuTrigger3') menuTrigger3!: MatMenuTrigger;

    @HostListener('window:resize', ['$event'])
    onResize(event: Event) {
        const width = window.innerWidth;
        if (width <= 1050) {
            if (this.menuTrigger && this.menuTrigger.menuClosed) this.menuTrigger.closeMenu();
            if (this.menuTrigger2 && this.menuTrigger2.menuClosed) this.menuTrigger2.closeMenu();
        }
        if (width > 1050) {
            if (this.menuTrigger3 && this.menuTrigger3.menuClosed) this.menuTrigger3.closeMenu();
        }
    }
    constructor() {
        if (this.isLoggedIn()) {
            this.chatHubService = inject(ChatHubService);
            this.chatService = inject(ChatService);
        }
    }
    currentRoute: string = '';

    logout(): void {
        this.localStorageService.logout();
        this.navigationService.goToLogin();
        this.userService.clearImageSrc();
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    goToLogin(): void {
        this.navigationService.goToLogin();
    }

    goToProfile(): void {
        this.navigationService.goToProfile();
    }

    user!: UserProfile;
    notifications: NotificationDTO[] = [];
    badgeCount: number = 0;
    ngOnInit(): void {
        if (this.isLoggedIn()) {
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
                    this.chatHubService.onMessageReceived((message: Message) =>
                        this.showMessage(message)
                    );
                })
                .catch((err) => console.error(err));

            this.userService.getUser(this.localStorageService.getUserId()).subscribe({
                next: (user: UserProfile) => {
                    this.user = user;
                    if (user.profilePictureFile) {
                        let image = `data:${user.mimeType};base64,${user.profilePictureFile}`;
                        this.userService.updateImageSrc(image);
                    }
                },
                error: (err) => {},
            });

            this.getUserNotifications();
        }
    }

    isActive(path: string): boolean {
        const currentUrl = (this.activatedRoute.snapshot as any)._routerState.url;
        return currentUrl.includes(path);
    }

    menuVisible = false;

    getUserNotifications(): void {
        this.notificationService
            .getUserNotifications(
                this.localStorageService.getUserId(),
                this.notifications.length,
                NotificationConstants.notificationTake
            )
            .subscribe({
                next: (response: Response<NotificationDTO[]>) => {
                    if (response.success) {
                        if (response.data!.length < 10) {
                            this.allNotificationsLoaded.set(true);
                        }
                        this.notifications = [...this.notifications, ...response.data!];
                        if (!this.notifsReady()) {
                            this.notifsReady.set(true);
                            this.badgeCount = response.count;
                        }
                    }
                },
            });
    }

    onMenuOpened() {
        setTimeout(() => {
            const scrollContainer = document.querySelector('.mat-mdc-menu-content');
            if (scrollContainer) {
                scrollContainer.addEventListener('scroll', this.onScroll);
            }
        }, 100);
    }

    onScroll = (event: Event) => {
        const target = event.target as HTMLElement;
        const { scrollTop, scrollHeight, clientHeight } = target;
        const isBottom = scrollTop + clientHeight >= scrollHeight;

        if (isBottom && !this.isLoading() && !this.allNotificationsLoaded()) {
            this.isLoading.set(true);
            this.getUserNotifications();
            this.isLoading.set(false);
        }
    };

    toggleMenu(): void {
        this.menuVisible = !this.menuVisible;
    }

    goToAdminDashboard(): void {
        this.navigationService.gotToAdminDashboard();
    }

    goToChats(): void {
        this.navigationService.goToChats();
    }

    getRole(): string | null | undefined {
        return this.authService.getCurrentUser()?.role;
    }

    goToLectures(): void {
        this.navigationService.goToLectures();
    }

    markAsRead(notif: NotificationDTO): void {
        if (notif.isRead) return;
        this.notificationService.markAsRead(notif.id).subscribe({
            next: (response: Response<string>) => {
                if (response.success) {
                    notif.isRead = true;
                    this.badgeCount--;
                }
            },
        });
    }

    markAsUnread(notif: NotificationDTO): void {
        this.notificationService.markAsUnread(notif.id).subscribe({
            next: (response: Response<string>) => {
                if (response.success) {
                    notif.isRead = false;
                    this.badgeCount++;
                }
            },
        });
    }

    markAllAsRead(notifs: NotificationDTO[]): void {
        this.notificationService.markAllAsRead(this.localStorageService.getUserId()).subscribe({
            next: (response: Response<string>) => {
                if (response.success) {
                    this.notifications.forEach((n) => (n.isRead = true));
                    this.badgeCount = 0;
                }
            },
        });
    }

    goToChat(notif: NotificationDTO, chatId: number): void {
        this.markAsRead(notif);
        this.navigationService.goToChats(chatId);
    }

    isChatRoute(): boolean {
        return this.navigationService.isChatRoute();
    }

    showMessage(message: Message): void {
        if (this.isChatRoute()) return;
        this.chatService.getChatById(message.chatId).subscribe({
            next: (response: Response<Chat>) => {
                if (response.success) {
                    const c = response.data;
                    if (message.sender.id != this.localStorageService.getUserId()) {
                        let newNotif: AddNotificationDTO;
                        if (!c?.isGroup) {
                            newNotif = {
                                userId: this.localStorageService.getUserId(),
                                title: message.sender.firstName + ' ' + message.sender.lastName,
                                message: message.content,
                                notificationType: NotificationType.Message,
                                isRead: false,
                                recievedAt: new Date(message.timestamp),
                                chatId: c!.id,
                            };
                        } else {
                            newNotif = {
                                userId: this.localStorageService.getUserId(),
                                title:
                                    c.name ||
                                    c.users.map((p) => p.firstName + ' ' + p.lastName).join(', '),
                                message: message.content,
                                notificationType: NotificationType.Message,
                                isRead: false,
                                recievedAt: new Date(message.timestamp),
                                chatId: c!.id,
                            };
                        }
                        this.notificationService.addNotification(newNotif).subscribe({
                            next: (response: Response<NotificationDTO>) => {
                                if (response.success) {
                                    this.notifications.unshift(response.data!);
                                    this.badgeCount++;
                                }
                            },
                        });
                    }
                }
            },
        });
    }
}
