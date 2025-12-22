import { LoaderService } from './../../../../shared/services/loaderService/loader.service';
import { ChatHubService } from './../../../../shared/services/chatHubService/chat-hub.service';
import { ChangePasswordDTO } from './../../../../shared/models/changePasswordDTO';
import { Component, inject, OnInit, signal, Signal, WritableSignal } from '@angular/core';
import { UserService } from '../../../../shared/services/userService/user.service';
import { ActivatedRoute } from '@angular/router';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import {
    AbstractControl,
    FormBuilder,
    FormControl,
    FormGroup,
    ValidationErrors,
    Validators,
} from '@angular/forms';
import { ValidationService } from '../../../../shared/services/validation/validation.service';
import { UserProfileDTO } from '../../../../shared/models/UserProfileDTO';
import { Response } from '../../../../shared/models/response.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { ChatService } from '../../../../shared/services/chatService/chat.service';
import { firstValueFrom } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { PopupComponent } from '../../../../shared/components/popupComponent/popup.component';
import { NavigationService } from '../../../../core/services/navigation.service';
import { AgendaService } from '../../../../shared/services/agendaService/agenda.service';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { LectureDetailsComponent } from '../../../../shared/components/lectureDetails/lectureDetails.component';
import { environment } from '../../../../../environments/environment';

@Component({
    selector: 'app-profilePage',
    imports: [SharedImportsModule],
    templateUrl: './profilePage.component.html',
    styleUrls: ['./profilePage.component.scss'],
})
export class ProfilePageComponent implements OnInit {
    private readonly userService: UserService = inject(UserService);
    private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly formBuilder: FormBuilder = inject(FormBuilder);
    public readonly validationService: ValidationService = inject(ValidationService);
    private readonly chatService: ChatService = inject(ChatService);
    private readonly chatHubService: ChatHubService = inject(ChatHubService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    public dialog: MatDialog = inject(MatDialog);

    translateService: TranslateService = inject(TranslateService);
    navigationService: NavigationService = inject(NavigationService);
    private readonly agendaService: AgendaService = inject(AgendaService);

    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();
    editMode: WritableSignal<boolean> = signal(false);
    pictureMode: WritableSignal<boolean> = signal(false);
    uploadedPhoto: WritableSignal<boolean> = signal(false);
    notFound: WritableSignal<boolean> = signal(false);
    passMode: WritableSignal<boolean> = signal(false);
    isLoading: WritableSignal<boolean> = signal<boolean>(false);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
    }
    agendaReady: WritableSignal<boolean> = signal(false);

    readonly dateFormat = environment.dateFormats.shortDate;
    readonly timeFormat = environment.dateFormats.time;

    user!: UserProfileDTO;

    public profileForm!: FormGroup;

    ngOnInit() {
        this.getUser();
    }

    agenda!: AgendaDTO[] | undefined;

    getAgenda(targetUserId: number): void {
        this.agendaService.getAgenda().subscribe({
            next: (response: Response<AgendaDTO[]>) => {
                if (response.success) {
                    this.agenda = response.data;
                    this.agendaReady.set(true);
                } else {
                    this.notFound.set(true);
                }
            },
        });
    }

    userPageId!: number;
    imageSrc!: string;
    getUser(change: boolean = false): void {
        this.activatedRoute.paramMap.subscribe((params) => {
            const id = Number(params.get('id'));
            this.userPageId = id;
            this.userService.getUser(id).subscribe({
                next: (user: UserProfileDTO) => {
                    if (user != null) {
                        this.notFound.set(false);
                        this.user = user;
                        this.profileForm = this.formBuilder.group({
                            firstName: new FormControl(this.user.firstName, [Validators.required]),
                            lastName: new FormControl(this.user.lastName, [Validators.required]),
                            jobTitle: new FormControl(this.user.jobTitle),
                            companyName: new FormControl(this.user.company, [Validators.required]),
                            department: new FormControl(this.user.department),
                            office_location: new FormControl(this.user.officeLocation),
                            position: new FormControl(this.user.position),
                        });
                        if (this.user.profilePictureFile) {
                            this.imageSrc = '';
                            this.imageSrc = `data:${this.user.mimeType};base64,${this.user.profilePictureFile}`;
                            if (change) {
                                this.userService.updateImageSrc(this.imageSrc);
                            }
                        }
                        this.getAgenda(id);
                    } else {
                        this.notFound.set(true);
                    }
                },
                error: (err) => {
                    this.notFound.set(true);
                    const popupData = {
                        title: this.translateService.translate('profile'),
                        message: this.translateService.translate('userNotFound'),
                    };
                    this.dialog
                        .open(PopupComponent, {
                            data: popupData,
                        })
                        .afterClosed()
                        .subscribe(() => {
                            this.navigationService.goToHome();
                        });
                },
            });
        });
    }

    getLoggedUserId(): number {
        if (this.isLoggedIn()) return this.localStorageService.getUserId();
        return 0;
    }

    goToLecturePage(lectureId: string) {
        this.navigationService.goToLecture(lectureId);
    }

    changeMode(): void {
        this.editMode.update((x) => !x);
    }

    submitForm(): void {
        if (!this.profileForm.valid) {
            return;
        }
        const userDto = new UserProfileDTO(
            Number(this.user.id),
            this.profileForm.value.firstName,
            this.profileForm.value.lastName,
            this.user.email,
            this.profileForm.value.jobTitle,
            this.profileForm.value.companyName,
            this.profileForm.value.department,
            this.profileForm.value.office_location,
            this.profileForm.value.position,
            this.user.profilePicture,
            this.user.profilePictureFile,
            this.user.mimeType
        );

        this.userService.updateUser(userDto).subscribe({
            next: (response: Response<string>) => {
                if (response.success) {
                    this.editMode.set(false);
                    this.getUser();
                }
                const popupData = response.success
                    ? {
                          title: this.translateService.translate('profile'),
                          message: this.translateService.translate(response.data!),
                      }
                    : {
                          title: this.translateService.translate('error'),
                          message: this.translateService.translate(response.data!),
                      };

                this.dialog.open(PopupComponent, {
                    data: popupData,
                });
            },
            error: () => {},
        });
    }

    previewUrl: string | null = null;

    onFileSelected(event: Event): void {
        const input = event.target as HTMLInputElement;

        if (input.files && input.files.length > 0) {
            this.selectedFile = input.files[0];
            this.selectedFile.size;
            if (!this.selectedFile.type.startsWith('image/')) {
                return;
            }
            this.previewUrl = null;
            const reader = new FileReader();
            reader.onload = () => {
                this.previewUrl = reader.result as string;
            };
            reader.readAsDataURL(this.selectedFile);
            input.value = '';
        }
    }
    selectedFile: File | null = null;

    uploadPicture(): void {
        if (!this.selectedFile) {
            return;
        }
        this.previewUrl = null;
        const formData = new FormData();
        formData.append('file', this.selectedFile);
        formData.append('userId', String(this.user.id));
        formData.append('mimeType', this.selectedFile.type);
        this.userService.uploadPicture(formData).subscribe({
            next: (response: Response<string>) => {
                if (response.success) {
                    this.imageSrc = '';
                    this.getUser(true);
                    this.changePictureMode();
                }
                const popupData = response.success
                    ? {
                          title: this.translateService.translate('profile'),
                          message: this.translateService.translate(response.data!),
                      }
                    : {
                          title: this.translateService.translate('error'),
                          message: this.translateService.translate(response.data!),
                      };

                this.dialog.open(PopupComponent, {
                    data: popupData,
                });
            },
            error: () => {},
        });
    }

    changePictureMode(): void {
        this.pictureMode.update((x) => !x);
    }

    changeUploadMode(): void {
        this.uploadedPhoto.update((x) => !x);
    }

    passwordForm = this.formBuilder.group(
        {
            currentPassword: new FormControl('', [Validators.required]),
            newPassword: new FormControl('', [Validators.required]),
            confirmPassword: new FormControl('', [Validators.required]),
        },
        { validators: this.passwordMatchValidator }
    );

    changePassMode(): void {
        this.passMode.update((x) => !x);
        this.passwordForm.reset();
    }

    private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
        const password = control.get('newPassword');
        const confirmPassword = control.get('confirmPassword');

        if (!password || !confirmPassword) return null;

        if (password.value !== confirmPassword.value) {
            confirmPassword.setErrors({ passwordMismatch: true });
            return { passwordMismatch: true };
        } else {
            if (confirmPassword.hasError('passwordMismatch')) {
                confirmPassword.setErrors(null);
            }
            return null;
        }
    }

    changePassword(): void {
        if (this.passwordForm.valid) {
            const data = new ChangePasswordDTO(
                this.user.id,
                this.passwordForm.value.currentPassword ?? '',
                this.passwordForm.value.newPassword ?? ''
            );

            this.userService.changePassword(data).subscribe({
                next: (response: Response<string>) => {
                    if (response.success) this.changePassMode();
                    const popupData = response.success
                        ? {
                              title: this.translateService.translate('passChanged'),
                              message: this.translateService.translate(response.data!),
                          }
                        : {
                              title: this.translateService.translate('error'),
                              message: this.translateService.translate(response.data!),
                          };

                    this.dialog.open(PopupComponent, {
                        data: popupData,
                    });
                },
                error: () => {},
            });
        }
    }

    goToChats(chatId: number): void {
        this.navigationService.goToChats(chatId);
    }

    async openChat(user2Id: number): Promise<void> {
        const loggedUserId = this.getLoggedUserId();
        const users = [loggedUserId, user2Id];
        this.isLoading.set(true);

        try {
            const res = await firstValueFrom(this.chatService.createChat(null, null, users));

            if (res.success && res.data) {
                await this.chatHubService.addUsersToGroup(res.data!.id, users);
                this.goToChats(res.data!.id);
            }
        } catch (error) {
            console.error('Error removing participant:', error);
        } finally {
            this.isLoading.set(false);
        }
    }

    openInfo(agenda: AgendaDTO): void {
        this.dialog.open(LectureDetailsComponent, {
            data: agenda,
        });
    }

    isUserParticipant(agenda: AgendaDTO): boolean {
        return agenda.participants?.some((p) => p.user_Id == this.userPageId) ?? false;
    }
}
