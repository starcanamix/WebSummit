import { LectureFeedback } from './../../../../shared/models/lectureFeedback.model';
import { FeedbackFormModeEnum, FeedbackFromMode } from './../../model/feedbackFormMode.model';
import { AgendaUpdateParticipantDTO } from './../../../../shared/models/agendaUpdateParticipantDTO';
import { NavigationService } from './../../../../core/services/navigation.service';
import { AgendaService } from './../../../../shared/services/agendaService/agenda.service';
import { Component, inject, OnInit, Signal, signal, WritableSignal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { LectureFeedbackService } from '../../../../shared/services/lectureFeedbackService/lectureFeedback.service';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { LoaderService } from '../../../../shared/services/loaderService/loader.service';
import { FileStorageConstants } from '../../../../shared/constants/fileStorage.constants';
import { ParticipantDTO } from '../../../../shared/models/participantDTO';
import { ConfirmationDialogComponent } from '../../../../shared/components/confirmationDialog/confirmationDialog.component';
import { MatDialog } from '@angular/material/dialog';
import { environment } from '../../../../../environments/environment';
import { Subscription, take, finalize } from 'rxjs';
import { Response } from '../../../../shared/models/response.model';
import { PopupComponent } from '../../../../shared/components/popupComponent/popup.component';
import { User } from '../../../../shared/models/user.model';
import { ReviewFormComponent } from '../../components/reviewForm/reviewForm.component';
import { MatSnackBar } from '@angular/material/snack-bar';
import { PageEvent } from '@angular/material/paginator';

@Component({
    selector: 'app-lecture-details',
    imports: [SharedImportsModule],
    templateUrl: './lectureDetails.component.html',
    styleUrl: './lectureDetails.component.scss',
})
export class LectureDetailsComponent implements OnInit {
    private readonly dialog: MatDialog = inject(MatDialog);
    private readonly route: ActivatedRoute = inject(ActivatedRoute);
    private readonly lectureFeedbackService: LectureFeedbackService =
        inject(LectureFeedbackService);
    private readonly agendaService: AgendaService = inject(AgendaService);
    private readonly navigationService: NavigationService = inject(NavigationService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly translateService: TranslateService = inject(TranslateService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly snackBar: MatSnackBar = inject(MatSnackBar);

    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    ready: WritableSignal<boolean> = signal(false);
    notFound: WritableSignal<boolean> = signal(false);
    daysReady: WritableSignal<boolean> = signal(false);
    changed: WritableSignal<boolean> = signal(false);
    presentersReady: WritableSignal<boolean> = signal(false);
    feedbacks: WritableSignal<LectureFeedback[]> = signal<LectureFeedback[]>([]);
    isLoading: WritableSignal<boolean> = signal(false);
    isLoadingFeedbacks: WritableSignal<boolean> = signal(false);
    lectureLoaded: WritableSignal<boolean> = signal(false);
    reviewActive: WritableSignal<boolean> = signal(false);
    lecture: WritableSignal<AgendaDTO | null> = signal<AgendaDTO | null>(null);
    pageIndex: WritableSignal<number> = signal<number>(1);
    pageSize: WritableSignal<number> = signal<number>(10);
    feedbackCount: WritableSignal<number> = signal<number>(0);

    currentUserId = this.localStorageService.getUserId();

    protected readonly url = environment.STRAPI_URL;
    protected readonly dateFormat = environment.dateFormats.shortDate;
    protected readonly timeFormat = environment.dateFormats.time;

    protected feedbackFormMode: any;

    protected dialogSubscription!: Subscription;
    protected dialogSubscription2!: Subscription;

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnInit(): void {
        this.feedbackFormMode = FeedbackFormModeEnum;

        this.isLoading.set(true);
        this.lectureLoaded.set(false);
        const id = this.route.snapshot.paramMap.get('id');
        this.agendaService
            .getLectureById(id!)
            .pipe(finalize(() => this.isLoading.set(false)))
            .subscribe({
                next: (res) => {
                    if (res.success && res.data) {
                        this.lectureLoaded.set(true);
                        this.lecture.set(res.data);
                        this.loadFeedbacks();
                    } else {
                        this.navigationService.goToNotFound();
                    }
                },
                error: (err) => {
                    console.error(err);
                    this.navigationService.goToNotFound();
                },
            });
    }

    onPageChange(event: PageEvent): void {
        this.pageIndex.set(event.pageIndex + 1);
        this.pageSize.set(event.pageSize);
        this.loadFeedbacks();
    }

    loadFeedbacks(): void {
        this.isLoadingFeedbacks.set(true);
        this.lectureFeedbackService
            .getLectureFeedbacksByLectureId(
                this.lecture()!.documentId,
                this.pageIndex(),
                this.pageSize()
            )
            .pipe(finalize(() => this.isLoadingFeedbacks.set(false)))
            .subscribe({
                next: (res) => {
                    if (res.success && res.data) {
                        this.feedbacks.set(res.data.items);
                        this.feedbackCount.set(res.data.count);
                        this.lecture()!.averageRating = this.updateAverageRating();
                    }
                },
                error: (err) => {
                    this.snackBar.open(
                        this.translateService.translate('feedbackLoadError'),
                        this.translateService.translate('close'),
                        {
                            duration: 3000,
                        }
                    );
                    console.error(err);
                },
            });
    }

    getUpdatedDate(feedback: LectureFeedback): string {
        return feedback.createdAt > feedback.updatedAt ? feedback.createdAt : feedback.updatedAt;
    }

    openReviewForm(mode: FeedbackFromMode, feedback?: LectureFeedback) {
        this.dialog
            .open(ReviewFormComponent, {
                data: { mode, feedback, agenda: this.lecture() },
            })
            .afterClosed()
            .pipe()
            .subscribe((res: LectureFeedback) => {
                if (res) {
                    this.pageIndex.set(1);
                    this.loadFeedbacks();
                }
            });
    }

    updateAverageRating(): number {
        const total = this.feedbacks().reduce((sum, r) => sum + r.rating, 0);
        const average = total / this.feedbacks().length;
        return parseFloat(average.toFixed(2));
    }

    deleteReview(feedbackId: string) {
        this.dialog
            .open(ConfirmationDialogComponent, {
                data: {
                    title: 'Delete Review',
                    message: 'Are you sure you want to delete this review?',
                },
            })
            .afterClosed()
            .subscribe((res) => {
                if (res) {
                    this.isLoading.set(true);
                    this.lectureFeedbackService
                        .deleteLectureFeedback(feedbackId)
                        .pipe(finalize(() => this.isLoading.set(false)))
                        .subscribe((response) => {
                            if (response.success && response.data) {
                                this.loadFeedbacks();

                                this.snackBar.open(
                                    this.translateService.translate(response.data!),
                                    this.translateService.translate('close'),
                                    {
                                        duration: 3000,
                                        panelClass: ['snackbar-success'],
                                    }
                                );
                            } else {
                                this.snackBar.open(
                                    this.translateService.translate(res.errors[0]),
                                    this.translateService.translate('close'),
                                    {
                                        duration: 3000,
                                        panelClass: ['snackbar-success'],
                                    }
                                );

                                console.error(response.errors);
                            }
                        });
                }
            });
    }

    isCurrentTimeGreaterThan(dateString: Date) {
        const date = new Date(dateString);
        const now = new Date();

        return now > date;
    }

    toggleReviewMenu() {
        this.reviewActive.update((review) => !review);
    }

    getPresenterPicture(): string {
        let picture = FileStorageConstants.defaultProfilePicture;
        if (this.lecture()?.picture?.url ?? false) {
            picture = `${this.url}${this.lecture()?.picture.url}`;
        }

        return picture;
    }

    getUserPicture(profilePicture: string | null): string {
        return profilePicture ? profilePicture : 'assets/images/profile-placeholder.jpg';
    }

    registerOnLecture(
        title: string,
        agendaId: string,
        existingParticipants: ParticipantDTO[]
    ): void {
        const userId = this.localStorageService.getUserId();
        if (existingParticipants.some((element) => element.user_Id == userId)) return;

        const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
            data: {
                title: title,
                message: `${this.translateService.translate('registerOnLecture')}`,
            },
        });
        this.dialogSubscription = dialogRef
            .afterClosed()
            .pipe(take(1))
            .subscribe((result) => {
                if (result) {
                    this.isLoading.set(true);

                    const data = new AgendaUpdateParticipantDTO(userId);

                    this.agendaService
                        .registerParticipant(data, agendaId)
                        .pipe(finalize(() => this.isLoading.set(false)))
                        .subscribe({
                            next: (response: Response<string>) => {
                                if (response.success) {
                                    existingParticipants.push({
                                        id: Date.now(),
                                        user_Id: userId,
                                    });

                                    const popupData = {
                                        title: title,
                                        message: this.translateService.translate(response.data!),
                                    };
                                    this.dialog.open(PopupComponent, {
                                        data: popupData,
                                    });
                                } else {
                                    const popupData = {
                                        title: title,
                                        message: this.translateService.translate(
                                            response.errors[0]
                                        ),
                                    };
                                    this.dialog.open(PopupComponent, {
                                        data: popupData,
                                    });
                                }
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

                this.agendaService
                    .removeParticipant(agendaId, userId)
                    .pipe(finalize(() => this.isLoading.set(false)))
                    .subscribe({
                        next: (response: Response<string>) => {
                            if (response.success) {
                                const index = existingParticipants.findIndex(
                                    (p) => p.user_Id == userId
                                );
                                if (index !== -1) {
                                    existingParticipants.splice(index, 1);
                                }

                                const popupData = {
                                    title: title,
                                    message: this.translateService.translate(response.data!),
                                };
                                this.dialog.open(PopupComponent, {
                                    data: popupData,
                                });
                            } else {
                                const popupData = {
                                    title: title,
                                    message: this.translateService.translate(response.errors[0]),
                                };
                                this.dialog.open(PopupComponent, {
                                    data: popupData,
                                });
                            }
                        },
                    });
            }
        });
    }

    goToLogin(): void {
        this.navigationService.goToLoginWithReturnUrl();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.dialogSubscription?.unsubscribe();
        this.dialogSubscription2?.unsubscribe();
    }
}
