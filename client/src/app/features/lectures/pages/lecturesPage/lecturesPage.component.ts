import {
    ChangeDetectionStrategy,
    Component,
    DestroyRef,
    inject,
    OnDestroy,
    OnInit,
    Signal,
    signal,
    WritableSignal
} from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { Response } from '../../../../shared/models/response.model';
import { AgendaService } from '../../../../shared/services/agendaService/agenda.service';
import { MatDialog } from '@angular/material/dialog';
import { PopupComponent } from '../../../../shared/components/popupComponent/popup.component';
import { ConfirmationDialogComponent } from '../../../../shared/components/confirmationDialog/confirmationDialog.component';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { AgendaUpdateParticipantDTO } from '../../../../shared/models/agendaUpdateParticipantDTO';
import { ParticipantDTO } from '../../../../shared/models/participantDTO';
import { LoaderService } from '../../../../shared/services/loaderService/loader.service';
import { NavigationService } from '../../../../core/services/navigation.service';
import { LectureDetailsComponent } from '../../../../shared/components/lectureDetails/lectureDetails.component';
import { PageEvent } from '@angular/material/paginator';
import { Subscription } from 'rxjs';
import { AgendaDaysAndPresentersDTO } from '../../../../shared/models/agendaDaysAndPresentersDTO';
import { environment } from '../../../../../environments/environment';

@Component({
    selector: 'app-lectures-page',
    imports: [SharedImportsModule],
    templateUrl: './lecturesPage.component.html',
    styleUrl: './lecturesPage.component.scss',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LecturesPageComponent implements OnInit, OnDestroy {
    private readonly translateService: TranslateService = inject(TranslateService);
    private readonly agendaService: AgendaService = inject(AgendaService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly navigationService: NavigationService = inject(NavigationService);
    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    private destroyRef = inject(DestroyRef);
    public ready: WritableSignal<boolean> = signal(false);
    public notFound: WritableSignal<boolean> = signal(false);
    public daysReady: WritableSignal<boolean> = signal(false);
    public changed: WritableSignal<boolean> = signal(false);
    public presentersReady: WritableSignal<boolean> = signal(false);
    public dialog: MatDialog = inject(MatDialog);

    agenda: AgendaDTO[] | null | undefined;
    presenters!: string[];
    days!: string[];

    isLoading: WritableSignal<boolean> = signal(false);

    readonly dateFormat = environment.dateFormats.shortDate
    readonly timeFormat = environment.dateFormats.time

    public totalCount: WritableSignal<number> = signal<number>(0);
    public pageIndex: WritableSignal<number> = signal<number>(1);
    public pageSize: WritableSignal<number> = signal<number>(10);

    readonly panelOpenState = signal(false);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnInit(): void {
        this.getDaysAndPresenters();
        this.getAgendaSorted();
    }

    openInfo(agenda: AgendaDTO): void {
        this.dialog.open(LectureDetailsComponent, {
            data: agenda,
            width: '800px',
        });
    }

    search: WritableSignal<string> = signal<string>('');
    sort: WritableSignal<string> = signal<string>('');
    presenter: WritableSignal<string> = signal<string>('');
    day: WritableSignal<string> = signal<string>('');

    getDaysAndPresenters(): void {
        this.agendaService.getDaysAndPresenters().subscribe({
            next: (response: Response<AgendaDaysAndPresentersDTO[]>) => {
                this.presenters = Array.from(
                    new Set(
                        response.data
                            ?.map((x) => x.presenter)
                            .filter((p) => !!p)
                    )
                );
                this.days = Array.from(
                    new Set(
                        response.data
                            ?.map((x) => new Date(x.event_Time_Start).toISOString().split('T')[0])
                            .filter((p) => !!p)
                    )
                );
                this.daysReady.set(true);
                this.presentersReady.set(true);
            },
        });
    }

    getAgendaSorted(): void {
        const search = this.search();
        let sort = '';
        let sortMode = '';
        switch (this.sort()) {
            case 'dateasc':
                sort = 'event_time_start';
                sortMode = 'asc';
                break;
            case 'datedesc':
                sort = 'event_time_start';
                sortMode = 'desc';
                break;
            case 'titleaz':
                sort = 'title';
                sortMode = 'asc';
                break;
            case 'titleza':
                sort = 'title';
                sortMode = 'desc';
                break;
        }
        const presenter = this.presenter();
        const date = this.day();
        this.ready.set(false);
        this.agendaService
            .getAgendaSorted(
                search,
                sort,
                sortMode,
                presenter,
                date,
                this.pageIndex(),
                this.pageSize()
            )
            .subscribe({
                next: (response: Response<AgendaDTO[]>) => {
                    if (response.success) {
                        this.agenda = response.data
                        this.ready.set(true);
                        this.totalCount.set(response.count);
                    } else {
                        this.notFound.set(true);
                    }
                    this.ready.set(true);
                },
            });
    }

    private dialogSubscription?: Subscription;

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
        this.dialogSubscription = dialogRef.afterClosed().subscribe((result) => {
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

    private dialogSubscription2?: Subscription;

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

                const data = new AgendaUpdateParticipantDTO(userId);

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
        this.navigationService.goToLoginWithReturnUrl();
    }

    onPageChange(event: PageEvent): void {
        this.pageIndex.set(event.pageIndex + 1);
        this.pageSize.set(event.pageSize);
        this.getAgendaSorted();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.dialogSubscription?.unsubscribe();
        this.dialogSubscription2?.unsubscribe();
    }

    agendaColors: string[] = ['rgb(194, 147, 156)', 'rgb(131, 201, 197)', 'rgb(234, 174, 110)'];

    getColor(index: number): string {
        return this.agendaColors[index % this.agendaColors.length];
    }
}
