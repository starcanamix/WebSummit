import { TranslateService } from './../../../../core/internationalization/translate.service';
import { Chat } from './../../../../shared/models/chat.model';
import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { User } from '../../../../shared/models/user.model';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ChatService } from '../../../../shared/services/chatService/chat.service';
import { ChatHubService } from '../../../../shared/services/chatHubService/chat-hub.service';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { UserService } from '../../../../shared/services/userService/user.service';
import { AbstractControl, FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { UserQueryParams } from '../../../adminDashboard/models/userQueryParams';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { firstValueFrom } from 'rxjs';
import { FileStorageConstants } from '../../../../shared/constants/fileStorage.constants';
import * as signalR from '@microsoft/signalr';

@Component({
    selector: 'app-chat-members',
    imports: [SharedImportsModule],
    templateUrl: './chatMembers.component.html',
    styleUrl: './chatMembers.component.scss',
})
export class ChatMembersComponent implements OnInit {
    dialogRef: MatDialogRef<ChatMembersComponent> = inject(MatDialogRef);
    data = inject<{ selectedChat: Chat }>(MAT_DIALOG_DATA);

    private readonly chatService: ChatService = inject(ChatService);
    private readonly chatHubService: ChatHubService = inject(ChatHubService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly fb: FormBuilder = inject(FormBuilder);
    private readonly translateService: TranslateService = inject(TranslateService);

    searchActive: WritableSignal<boolean> = signal<boolean>(false);
    chat: WritableSignal<Chat> = signal<Chat>(this.data.selectedChat);
    participants: WritableSignal<User[]> = signal<User[]>([...this.data.selectedChat.users]);
    fetchedUsers: WritableSignal<User[]> = signal<User[]>([]);
    isLoading: WritableSignal<boolean> = signal<boolean>(false);

    protected currentUserId!: number;
    protected profileForm!: FormGroup;

    userAddedListener = (chatId: number, userId: number) => {
        if (chatId != this.chat().id) return;
        this.userService.getUserById(userId).subscribe((res) => {
            if (res.success && res.data) {
                const participant = res.data!;

                this.participants.update((participants) => [...participants, participant]);
            }
        });
    };

    userRemovedListener = (chatId: number, userId: number) => {
        if (chatId != this.chat().id) return;
        if (userId == this.currentUserId) {
            this.close();
            return;
        }

        this.userService.getUserById(userId).subscribe((res) => {
            if (res.success && res.data) {
                const participant = res.data!;
                this.participants.update((participants) =>
                    participants.filter((p) => p.id != participant.id)
                );
            }
        });
    };

    loadListeners() {
        this.chatHubService.onUserAdded(this.userAddedListener);
        this.chatHubService.onUserRemoved(this.userRemovedListener);
    }

    destroyListeners() {
        this.chatHubService.offUserAdded(this.userAddedListener);
        this.chatHubService.offUserRemoved(this.userRemovedListener);
    }

    ngOnInit(): void {
        const connectionState = this.chatHubService.getConnectionState();

        if (connectionState !== signalR.HubConnectionState.Connected) {
            console.error(this.translateService.translate('chatHubNotConnected'));
            this.dialogRef.close();
            return;
        }

        this.currentUserId = this.localStorageService.getUserId();

        this.profileForm = this.fb.group({
            username: new FormControl(''),
        });

        this.loadListeners();
    }

    close() {
        this.dialogRef.close();
    }

    userExists(user: User): boolean {
        return this.participants().findIndex((p) => p.id == user.id) != -1;
    }

    showUserList() {
        if (this.user?.value.length < 3) {
            this.fetchedUsers.set([]);
        } else {
            this.searchActive.set(true);
            const userParams: UserQueryParams = {
                username: this.user?.value,
            };

            this.userService.getUsers(userParams).subscribe((res) => {
                const users = res.items;
                if (users) {
                    this.fetchedUsers.set([...users]);
                }
            });
        }
    }

    getProfilePicture(profilePicture: string | null): string {
        return profilePicture ? profilePicture : FileStorageConstants.defaultProfilePicture;
    }

    addParticipant(participant: User, event: Event) {
        if (this.participants().findIndex((p) => p.id == participant.id) != -1) {
            if(event) event.stopPropagation();
            return;
        }

        if (this.participants().findIndex((p) => p.id == participant.id) != -1) return;
        this.isLoading.set(true);

        this.chatService.addParticipantToChat(this.chat().id, participant.id).subscribe((res) => {
            if (res.success) {
                this.chatHubService.joinChat(this.chat().id, participant.id);
                this.chatHubService.userAdded(this.chat().id, participant.id);
                this.fetchedUsers.set([]);
                this.user?.setValue('');
            }
            this.isLoading.set(false);
        });
    }

    async removeParticipant(participant: User): Promise<void> {
        this.isLoading.set(true);
        try {
            const res = await firstValueFrom(
                this.chatService.removeParticipantFromChat(this.chat().id, participant.id)
            );

            if (res.success) {
                await this.chatHubService.userRemoved(this.chat().id, participant.id);
                await this.chatHubService.leaveChat(this.chat().id, participant.id);
            }
        } catch (error) {
            console.error(error);
        } finally {
            this.isLoading.set(false);
        }
    }

    get form(): FormGroup {
        return this.profileForm;
    }

    get user(): AbstractControl | null {
        return this.profileForm.get('username');
    }

    get participantsCount(): number {
        return this.participants().length;
    }

    ngOnDestroy(): void {
        this.destroyListeners();
    }
}
