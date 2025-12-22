import { UserQueryParams } from './../../../adminDashboard/models/userQueryParams';
import { ChatHubService } from './../../../../shared/services/chatHubService/chat-hub.service';
import { ChatService } from './../../../../shared/services/chatService/chat.service';
import { UserService } from './../../../../shared/services/userService/user.service';
import { LocalStorageService } from './../../../../shared/services/localStorage/localStorage.service';
import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { AbstractControl, FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { User } from '../../../../shared/models/user.model';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Response } from '../../../../shared/models/response.model';
import { Chat } from '../../../../shared/models/chat.model';
import { FileStorageConstants } from '../../../../shared/constants/fileStorage.constants';

@Component({
    selector: 'app-add-members',
    imports: [SharedImportsModule],
    templateUrl: './addMembers.component.html',
    styleUrl: './addMembers.component.scss',
})
export class AddMembersComponent implements OnInit {
    dialogRef: MatDialogRef<AddMembersComponent> = inject(MatDialogRef);
    data = inject<{ selectedChat: Chat }>(MAT_DIALOG_DATA);

    private readonly chatService: ChatService = inject(ChatService);
    private readonly chatHubService: ChatHubService = inject(ChatHubService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly fb: FormBuilder = inject(FormBuilder);

    chat: WritableSignal<Chat> = signal<Chat>(this.data.selectedChat);
    searchActive: WritableSignal<boolean> = signal<boolean>(false);
    participants: WritableSignal<User[]> = signal<User[]>([]);
    initialParticipants: WritableSignal<User[]> = signal<User[]>([]);
    fetchedUsers: WritableSignal<User[]> = signal<User[]>([]);
    keepMessages: WritableSignal<boolean> = signal<boolean>(false);

    protected currentUserId!: number;
    protected profileForm!: FormGroup;

    ngOnInit() {
        this.currentUserId = this.localStorageService.getUserId();

        this.profileForm = this.fb.group({
            username: new FormControl(''),
            chatName: new FormControl(''),
        });

        this.chat().users.forEach((user) => {
            this.addParticipant(user, null);
        });

        this.initialParticipants.set([...this.participants()]);
    }

    isNotInitialParticipant(participantId: number): boolean {
        return !this.initialParticipants().some((p) => p.id === participantId);
    }

    createChat(): void {
        const newChatName: string = this.participants().length > 2 ? this.chatName?.value : null;
        const newChatAdminid: number | null =
            this.participants().length > 2 ? this.currentUserId : null;
        const newChatParticipants = this.participants().map((p) => p.id);

        this.chatService.createChat(newChatName, newChatAdminid, newChatParticipants).subscribe({
            next: (res: Response<Chat>) => {
                if (res.success && res.data) {
                    const newChat = res.data!;
                    if (this.keepMessages())
                        this.chatService
                            .copyChatMessages(this.chat().id, newChat.id)
                            .subscribe((res) => {
                                if (res.success) {
                                    this.chatHubService.addUsersToGroup(
                                        newChat.id,
                                        newChatParticipants
                                    );
                                    this.dialogRef.close(newChat);
                                }
                            });
                    else {
                        this.chatHubService.addUsersToGroup(newChat.id, newChatParticipants);
                        this.dialogRef.close(res.data!);
                    }
                } else {
                    console.error(res.errors);
                    this.dialogRef.close(null);
                }
            },
            error: (err) => {
                console.error(err);
                this.dialogRef.close(null);
            },
        });
    }

    cancel() {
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

            if (this.chat().isCompany && !this.chat().name.includes('+')) {
                this.userService
                    .getUsersByCompanyName(userParams, this.chat().name)
                    .subscribe((res) => {
                        if(res.success && res.data) {
                            const users = res.data;
                            if (users) {
                                this.fetchedUsers.set([...users]);
                            }
                        }
                        else {
                            console.log(res.errors);
                        }
                    });
            } else {
                this.userService.getUsers(userParams)
                .subscribe((res) => {
                    const users = res.items;
                    if (users) {
                        this.fetchedUsers.set([...users]);
                    }
                });
            }
        }
    }

    getProfilePicture(profilePicture: string | null): string {
        return profilePicture ? profilePicture : FileStorageConstants.defaultProfilePicture;
    }

    addParticipant(participant: User, event: Event | null) {
        if (this.participants().findIndex((p) => p.id == participant.id) != -1) {
            if (event) event.stopPropagation();
            return;
        }

        this.participants.update((participants) => [...participants, participant]);
        this.fetchedUsers.set([]);
        this.user?.setValue('');
    }

    removeParticipant(participant: User) {
        this.participants.update((participants) =>
            participants.filter((p) => p.id != participant.id)
        );
    }

    get form(): FormGroup {
        return this.profileForm;
    }

    get user(): AbstractControl | null {
        return this.profileForm.get('username');
    }

    get chatName(): AbstractControl | null {
        return this.profileForm.get('chatName');
    }

    get participantsCount(): number {
        return this.participants().length;
    }
}
