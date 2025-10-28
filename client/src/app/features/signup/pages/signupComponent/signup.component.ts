import { Component, inject, signal, WritableSignal } from '@angular/core';
import { FormBuilder, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { ValidationService } from '../../../../shared/services/validation/validation.service';
import { NavigationService } from '../../../../core/services/navigation.service';
import { AuthService } from '../../../../shared/services/authService/auth.service';
import { SignupRequest } from '../../models/SignupRequest';
import { MatDialog } from '@angular/material/dialog';
import { LoaderService } from '../../../../shared/services/loaderService/loader.service';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { PopupComponent } from '../../../../shared/components/popupComponent/popup.component';
import { TranslateMenuComponent } from '../../../../shared/components/translateMenu/translateMenu.component';
import { TranslateService } from '../../../../core/internationalization/translate.service';

@Component({
    selector: 'app-signup',
    imports: [SharedImportsModule, TranslateMenuComponent],
    templateUrl: './signup.component.html',
    styleUrl: './signup.component.scss',
})
export class SignupComponent {
    private readonly fb = inject(FormBuilder);
    private readonly authService: AuthService = inject(AuthService);
    private readonly navigationService = inject(NavigationService);
    public readonly validationService = inject(ValidationService);
    public readonly dialog: MatDialog = inject(MatDialog);
    public loaderService: LoaderService = inject(LoaderService);
    private readonly translateService: TranslateService = inject(TranslateService);

    isLoading: WritableSignal<boolean> = signal(false);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    public form = this.fb.group(
        {
            firstName: ['', Validators.required],
            lastName: ['', Validators.required],
            email: ['', [Validators.required, Validators.pattern('^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$')]],
            company: ['', Validators.required],
            password: ['', [Validators.required, Validators.pattern('^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$')]],
            confirmPassword: ['', Validators.required],
        },
        {
            validators: this.passwordMatchValidator,
        }
    );

    submitForm(): void {
        this.isLoading.set(true);

        if (
            !this.form.value.email ||
            !this.form.value.password ||
            !this.form.value.firstName ||
            !this.form.value.lastName ||
            !this.form.value.company
        ) {
            return;
        }

        const signupRequest: SignupRequest = {
            firstName: this.form.value.firstName,
            lastName: this.form.value.lastName,
            email: this.form.value.email,
            company: this.form.value.company,
            password: this.form.value.password,
        };

        this.authService.signup(signupRequest).subscribe({
            next: (response) => {
                if (response?.success) {
                    this.isLoading.set(false);
                    const msg = response.data?.message || '';
                    this.dialog
                        .open(PopupComponent, {
                            data: {
                                title: this.translateService.translate('regSucc'),
                                message: this.translateService.translate(msg),
                            },
                        })
                        .afterClosed()
                        .subscribe(() => {
                            this.navigationService.goToLogin();
                        });
                } else {
                    this.dialog.open(PopupComponent, {
                        data: {
                            title: this.translateService.translate('regFail'),
                            message: response.errors.map((x) => this.translateService.translate(x)),
                        },
                    });
                }
                this.isLoading.set(false);
            },
            error: (err) => {
                this.dialog.open(PopupComponent, {
                    data: {
                        title: this.translateService.translate('error'),
                        message: this.translateService.translate('serverError'),
                    },
                });
                this.isLoading.set(false);
            },
        });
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

    get firstName(): AbstractControl | null {
        return this.form.get('firstName');
    }

    get lastName(): AbstractControl | null {
        return this.form.get('lastName');
    }

    get email(): AbstractControl | null {
        return this.form.get('email');
    }

    get password(): AbstractControl | null {
        return this.form.get('password');
    }

    get confirmPassword(): AbstractControl | null {
        return this.form.get('confirmPassword');
    }

    get companyName(): AbstractControl | null {
        return this.form.get('company');
    }

    goToSignup(): void {
        this.navigationService.goToSignup();
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    goToLogin(): void {
        this.navigationService.goToLogin();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
    }
}
