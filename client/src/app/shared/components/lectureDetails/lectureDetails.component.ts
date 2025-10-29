import {
    Component, inject,
    OnInit,
    Signal,
    signal,
    WritableSignal
} from '@angular/core';
import { SharedImportsModule } from '../../modules/sharedImports.module';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { AgendaDTO } from '../../models/agendaDTO';
import { environment } from '../../../../environments/environment';
import { LocalStorageService } from '../../services/localStorage/localStorage.service';
import { ConfirmationDialogComponent } from '../confirmationDialog/confirmationDialog.component';
import { TranslateService } from '../../../core/internationalization/translate.service';
import { AgendaService } from '../../services/agendaService/agenda.service';
import { LoaderService } from '../../services/loaderService/loader.service';
import { NavigationService } from '../../../core/services/navigation.service';
import { ParticipantDTO } from '../../models/participantDTO';
import { AgendaUpdateParticipantDTO } from '../../models/agendaUpdateParticipantDTO';
import { Response } from '../../models/response.model';
import { PopupComponent } from '../popupComponent/popup.component';
import { Subscription, take } from 'rxjs';
@Component({
    selector: 'app-lecture-details',
    imports: [SharedImportsModule],
    templateUrl: './lectureDetails.component.html',
    styleUrl: './lectureDetails.component.scss',
})
export class LectureDetailsComponent implements OnInit {
    private dialogRef: MatDialogRef<LectureDetailsComponent> = inject(
        MatDialogRef<LectureDetailsComponent>
    );
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    private readonly translateService: TranslateService = inject(TranslateService);
    private readonly agendaService: AgendaService = inject(AgendaService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly navigationService: NavigationService = inject(NavigationService);

    public ready: WritableSignal<boolean> = signal(false);
    public notFound: WritableSignal<boolean> = signal(false);
    public daysReady: WritableSignal<boolean> = signal(false);
    public changed: WritableSignal<boolean> = signal(false);
    public presentersReady: WritableSignal<boolean> = signal(false);
    public dialog: MatDialog = inject(MatDialog);

    isLoading: WritableSignal<boolean> = signal(false);

    data = inject<AgendaDTO>(MAT_DIALOG_DATA);
    url = environment.STRAPI_URL;

    readonly dateFormat = environment.dateFormats.shortDate
    readonly timeFormat = environment.dateFormats.time

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnInit(): void {
        if (this.data?.picture?.url ?? false) {
            this.url = `${this.url}${this.data.picture.url}`;
        } else {
            this.url = './assets/images/profile-placeholder.jpg';
        }
    }

    private dialogSubscription?: Subscription;
    private dialogSubscription2?: Subscription;

    registerOnLecture(
        title: string,
        agendaId: string,
        existingParticipants: ParticipantDTO[]
    ): void {
        const userId = this.localStorageService.getUserId();
        existingParticipants.forEach((element) => {
            if (element.user_Id == userId) {
                return;
            }
        });

        const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
            data: {
                title: title,
                message: `${this.translateService.translate('registerOnLecture')}`,
            },
        });
        this.dialogSubscription = dialogRef.afterClosed().pipe(take(1)).subscribe((result) => {
            if (result) {
                this.isLoading.set(true);

                const data = new AgendaUpdateParticipantDTO(userId);

                this.agendaService.registerParticipant(data, agendaId).subscribe({
                    next: (response: Response<string>) => {
                        if (response.success) {
                            existingParticipants.push({
                                id: Date.now(),
                                user_Id: userId,
                            });
                        }
                        this.isLoading.set(false);
                        const popupData = {
                            title: title,
                            message: this.translateService.translate(response.data!),
                        };
                        this.dialog.open(PopupComponent, {
                            data: popupData,
                        });
                    },
                });
            }
        });
    }

    isUserParticipant(agenda: AgendaDTO): boolean {
        return (
            agenda.participants?.some((p) => p.user_Id == this.localStorageService.getUserId()) ??
            false
        );
    }

    removeOnLecture(title: string, agendaId: string, existingParticipants: ParticipantDTO[]): void {
        const userId = this.localStorageService.getUserId();

        const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
            data: {
                title: title,
                message: `${this.translateService.translate('unregisterOnLecture')}`,
            },
        });
        this.dialogSubscription2 = dialogRef.afterClosed().subscribe((result) => {
            if (result) {
                this.isLoading.set(true);

                this.agendaService.removeParticipant(agendaId, userId).subscribe({
                    next: (response: Response<string>) => {
                        if (response.success) {
                            const index = existingParticipants.findIndex(
                                (p) => p.user_Id == userId
                            );
                            if (index !== -1) {
                                existingParticipants.splice(index, 1);
                            }
                        }
                        this.isLoading.set(false);
                        const popupData = {
                            title: title,
                            message: this.translateService.translate(response.data!),
                        };
                        this.dialog.open(PopupComponent, {
                            data: popupData,
                        });
                    },
                });
            }
        });
    }

    goToLogin(): void {
        this.close();
        this.navigationService.goToLoginWithReturnUrl();
    }

    close() {
        this.dialogRef.close();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.dialogSubscription?.unsubscribe();
        this.dialogSubscription2?.unsubscribe();
    }
}
