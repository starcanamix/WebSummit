import { NavigationService } from '../../../../../core/services/navigation.service';
import { Component, inject, signal, WritableSignal } from '@angular/core';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../../../shared/services/authService/auth.service';
import { MatDialog } from '@angular/material/dialog';
import { LoaderService } from '../../../../../shared/services/loaderService/loader.service';
import { PopupComponent } from '../../../../../shared/components/popupComponent/popup.component';
import { ConfirmationDialogComponent } from '../../../../../shared/components/confirmationDialog/confirmationDialog.component';
import { SharedImportsModule } from '../../../../../shared/modules/sharedImports.module';
import { ValidationService } from '../../../../../shared/services/validation/validation.service';
import { TranslateMenuComponent } from '../../../../../shared/components/translateMenu/translateMenu.component';
import { TranslateService } from '../../../../../core/internationalization/translate.service';
import { Subscription } from 'rxjs';

@Component({
    selector: 'app-reset-password.component',
    imports: [SharedImportsModule, TranslateMenuComponent],
    templateUrl: './resetPassword.component.html',
    styleUrl: './resetPassword.component.scss',
})
export class ResetPasswordComponent {
    private readonly fb: FormBuilder = inject(FormBuilder);
    private route: ActivatedRoute = inject(ActivatedRoute);
    private matDialog: MatDialog = inject(MatDialog);
    public authService: AuthService = inject(AuthService);
    public navigationService: NavigationService = inject(NavigationService);
    public loaderService: LoaderService = inject(LoaderService);
    public validationService: ValidationService = inject(ValidationService);
    private readonly translateService: TranslateService = inject(TranslateService);

    isLoading: WritableSignal<boolean> = signal(false);

    private token: string = '';

    public form = this.fb.group(
        {
            password: ['', [Validators.required, Validators.pattern('^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$')]],
            confirmPassword: ['', [Validators.required]],
        },
        { validators: this.passwordMatchValidator }
    );

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    ngOnInit(): void {
        this.route.queryParams.subscribe((params) => {
            this.token = params['token'];

            this.authService.validateResetToken(this.token).subscribe({
                next: (res) => {
                    if (!res.data) {
                        this.matDialog
                            .open(PopupComponent, {
                                data: {
                                    title: this.translateService.translate('expLink'),
                                    message: this.translateService.translate('expLinkDesc'),
                                },
                            })
                            .afterClosed()
                            .subscribe(() => {
                                this.navigationService.goToLogin();
                            });
                    }
                },
                error: () => {
                    this.matDialog
                        .open(PopupComponent, {
                            data: {
                                title: this.translateService.translate('expLink'),
                                message: this.translateService.translate('expLinkDesc'),
                            },
                        })
                        .afterClosed()
                        .subscribe(() => {
                            this.navigationService.goToLogin();
                        });
                },
            });
        });
    }

    submit(): void {
        this.isLoading.set(true);

        const { password } = this.form.value;

        if (!this.token) {
            return;
        }

        if (this.form.valid && this.token && password) {
            this.authService.confirmPasswordReset(this.token, password).subscribe(() => {
                this.matDialog
                    .open(PopupComponent, {
                        data: {
                            title: this.translateService.translate('passChanged'),
                            message: this.translateService.translate('succPass'),
                        },
                    })
                    .afterClosed()
                    .subscribe(() => {
                        this.navigationService.goToLogin();
                    });
                this.isLoading.set(false);
            });
        }
    }

    private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
        const password = control.get('password');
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

    private dialogSubscription?: Subscription;

    cancelRequest(): void {
        const dialogRef = this.matDialog.open(ConfirmationDialogComponent, {
            data: {
                title: this.translateService.translate('cancelReq'),
                message: this.translateService.translate('sureReturn'),
            },
        });

        this.dialogSubscription = dialogRef.afterClosed().subscribe((result) => {
            if (result) {
                this.goToLogin();
            }
        });
    }

    get password(): AbstractControl | null {
        return this.form.get('password');
    }

    get confirmPassword(): AbstractControl | null {
        return this.form.get('confirmPassword');
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    goToLogin(): void {
        this.navigationService.goToLogin();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.dialogSubscription?.unsubscribe();
    }
}
