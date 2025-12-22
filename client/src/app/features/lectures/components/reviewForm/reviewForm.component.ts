import { TranslateService } from './../../../../core/internationalization/translate.service';
import { LoaderService } from './../../../../shared/services/loaderService/loader.service';
import { LectureFeedbackService } from './../../../../shared/services/lectureFeedbackService/lectureFeedback.service';
import { LectureFeedbackConstants } from './../../../../shared/constants/lectureFeedback.constants';
import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { LectureFeedback } from '../../../../shared/models/lectureFeedback.model';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { FeedbackFormModeEnum, FeedbackFromMode } from '../../model/feedbackFormMode.model';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { finalize } from 'rxjs';
import { SaveLectureFeedbackRequest } from '../../../../shared/models/saveLectureFeedbackRequest.model';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
    selector: 'app-review-form',
    imports: [SharedImportsModule],
    templateUrl: './reviewForm.component.html',
    styleUrl: './reviewForm.component.scss',
})
export class ReviewFormComponent implements OnInit {
    dialogRef: MatDialogRef<ReviewFormComponent> = inject(MatDialogRef);
    data = inject<{ mode: FeedbackFromMode; feedback: LectureFeedback; agenda: AgendaDTO }>(
        MAT_DIALOG_DATA
    );

    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly lectureFeedbackService: LectureFeedbackService = inject(LectureFeedbackService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly fb: FormBuilder = inject(FormBuilder);
    private readonly snackBar: MatSnackBar = inject(MatSnackBar);
    private readonly translateService: TranslateService = inject(TranslateService);

    isLoading: WritableSignal<boolean> = signal<boolean>(false);

    protected currentUserId!: number;
    protected feedbackForm!: FormGroup;
    protected lectureFeedbackConstants: any;

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnInit(): void {
        this.lectureFeedbackConstants = LectureFeedbackConstants;
        this.currentUserId = this.localStorageService.getUserId();
        console.log(this.data.agenda);

        this.feedbackForm = this.fb.group({
            comment: [''],
            rating: [null, Validators.required],
        });

        if (this.data.mode == FeedbackFormModeEnum.Edit && this.data.feedback) {
            this.form.patchValue({
                comment: this.data.feedback.comment,
                rating: this.data.feedback.rating,
            });
        }
    }

    saveChanges() {
        this.isLoading.set(true);

        const request: SaveLectureFeedbackRequest = {
            rating: this.rating!.value,
            comment: this.comment?.value,
            userId: this.currentUserId,
            agendaId: this.data.agenda.documentId,
        };

        if (this.data.mode == FeedbackFormModeEnum.Create) {
            this.lectureFeedbackService
                .saveLectureFeedback(request)
                .pipe(finalize(() => this.isLoading.set(false)))
                .subscribe((res) => {
                    if (res.success && res.data) {
                        this.snackBar.open(this.translateService.translate("feedbackSaved"), this.translateService.translate("close"), {
                            duration: 3000,
                            panelClass: ['snackbar-success']
                        });

                        this.dialogRef.close();
                        this.dialogRef.close(res.data);
                    } else {
                        console.error(res.errors);
                        this.snackBar.open(this.translateService.translate(res.errors[0]), this.translateService.translate("close"), {
                            duration: 3000,
                            panelClass: ['snackbar-success']
                        });

                        this.dialogRef.close();
                    }
                });
        } else if (this.data.mode == FeedbackFormModeEnum.Edit) {
            this.lectureFeedbackService
                .updateLectureFeedback(request, this.data.feedback.documentId)
                .pipe(finalize(() => this.isLoading.set(false)))
                .subscribe((res) => {
                    if (res.success && res.data) {
                        const data: LectureFeedback = {
                            ...this.data.feedback,
                            rating: request.rating,
                            comment: request.comment,
                        };

                         this.snackBar.open(this.translateService.translate("feedbackSaved"), this.translateService.translate("close"), {
                            duration: 3000,
                            panelClass: ['snackbar-success']
                        });

                        this.dialogRef.close();

                        this.dialogRef.close(data);
                    } else {
                        console.error(res.errors);
                        this.snackBar.open(this.translateService.translate(res.errors[0]), this.translateService.translate("close"), {
                            duration: 3000,
                            panelClass: ['snackbar-success']
                        });

                        this.dialogRef.close();
                    }
                });
        }
    }

    close() {
        this.dialogRef.close(false);
    }

    get form(): FormGroup {
        return this.feedbackForm;
    }

    get comment(): AbstractControl | null {
        return this.feedbackForm.get('comment');
    }

    get rating(): AbstractControl | null {
        return this.feedbackForm.get('rating');
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
    }
}
