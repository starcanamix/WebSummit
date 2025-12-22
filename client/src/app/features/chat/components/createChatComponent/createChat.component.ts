import { ChatConstants } from './../../../../shared/constants/chat.constants';
import { ChatHubService } from './../../../../shared/services/chatHubService/chat-hub.service';
import { ChatService } from './../../../../shared/services/chatService/chat.service';
import { UserService } from './../../../../shared/services/userService/user.service';
import { LocalStorageService } from './../../../../shared/services/localStorage/localStorage.service';
import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { AbstractControl, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { User } from '../../../../shared/models/user.model';
import { UserQueryParams } from '../../../adminDashboard/models/userQueryParams';
import { MatDialogRef } from '@angular/material/dialog';
import { Response } from '../../../../shared/models/response.model';
import { Chat } from '../../../../shared/models/chat.model';
import { FileStorageConstants } from '../../../../shared/constants/fileStorage.constants';

@Component({
    selector: 'app-create-chat',
    imports: [SharedImportsModule],
    templateUrl: './createChat.component.html',
    styleUrl: './createChat.component.scss',
})
export class CreateChatComponent implements OnInit {
    public dialogRef: MatDialogRef<CreateChatComponent> = inject(MatDialogRef);

    private readonly chatService: ChatService = inject(ChatService);
    private readonly chatHubService: ChatHubService = inject(ChatHubService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly fb: FormBuilder = inject(FormBuilder);

    searchActive: WritableSignal<boolean> = signal<boolean>(false);
    participants: WritableSignal<User[]> = signal<User[]>([]);
    fetchedUsers: WritableSignal<User[]> = signal<User[]>([]);
    fetchedCompanies: WritableSignal<string[]> = signal<string[]>([]);
    selectedCompany: WritableSignal<string> = signal<string>("");
    chatType: WritableSignal<'personal' | 'company'> = signal<'personal' | 'company'>('personal');

    protected currentUserId!: number;
    protected profileForm!: FormGroup;
    protected chatConstants: any;

    ngOnInit() {
        this.chatConstants = ChatConstants;
        this.currentUserId = this.localStorageService.getUserId();

        this.profileForm = this.fb.group({
            username: new FormControl(''),
            chatName: new FormControl(''),
            companyName: new FormControl(''),
        });

        this.userService.getUserById(this.currentUserId).subscribe((res) => {
            if (res.success && res.data) {
                this.addParticipant(res.data, null);
            } else {
                console.error(res.errors);
            }
        });
    }

    activateSearch(event: Event) {
        event.stopPropagation();
        this.searchActive.set(true);
    }

    createChat(): void {
        if (this.chatType() === 'personal') this.createPersonalChat();
        else this.createCompanyChat();
    }

    createCompanyChat(): void {
        const companyName = this.selectedCompany();

        this.chatService.createCompanyChat(this.currentUserId, companyName).subscribe({
            next: (res: Response<Chat>) => {
                if (res.success) {
                    const chat = res.data!
                    console.log(chat);

                    if(chat.users.findIndex(u => u.id == this.currentUserId) == -1) {
                        this.companyName?.setErrors({ chatExists: true });
                        return;
                    }

                    this.companyName?.setErrors({ chatExists: false });

                    this.chatHubService.addUsersToGroup(chat.id, chat.users.map(u => u.id));
                    this.dialogRef.close(chat);
                } else {
                    console.error(res.errors);
                    this.dialogRef.close(null);
                }
            },
            error: (err: string) => {
                console.error(err);
                this.dialogRef.close(null);
            },
        });
    }

    createPersonalChat(): void {
        const newChatName: string = this.participants().length > 2 ? this.chatName?.value : null;
        const newChatAdminid: number | null = this.participants().length > 2 ? this.currentUserId : null;
        const newChatParticipants = this.participants().map((p) => p.id);


        this.chatService.createChat(newChatName, newChatAdminid, newChatParticipants).subscribe({
            next: (res: Response<Chat>) => {
                if (res.success) {
                    this.chatHubService.addUsersToGroup(res.data!.id, newChatParticipants);
                    this.dialogRef.close(res.data!);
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

    close() {
        this.dialogRef.close();
    }

    userExists(user: User): boolean {
        return this.participants().findIndex((p) => p.id == user.id) != -1;
    }

    showCompanyList() {
        if (this.companyName?.value.length < 1) {
            this.fetchedCompanies.set([]);
        } else {
            this.searchActive.set(true);
            const name = this.companyName?.value;
            this.userService.getCompanies(name).subscribe((res) => {
                if(res.success && res.data) {
                    const companies = res.data;
                    this.fetchedCompanies.set([...companies]);
                }
            });
        }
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

    selectCompany(company: string, event: Event | null) {
        if (this.selectedCompany() == company) {
            if(event) event.stopPropagation();
            return;
        }

        this.selectedCompany.set(company);
        this.companyName?.setValue("");
    }

    addParticipant(participant: User, event: Event | null) {
        if (this.participants().findIndex((p) => p.id == participant.id) != -1) {
            if(event) event.stopPropagation();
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

    get companyName(): AbstractControl | null {
        return this.profileForm.get('companyName');
    }

    get participantsCount(): number {
        return this.participants().length;
    }
}
