import { NavigationService } from './../../../../core/services/navigation.service';
import { LocalStorageService } from './../../../../shared/services/localStorage/localStorage.service';
import { ValidationService } from '../../../../shared/services/validation/validation.service';
import { Component, inject, signal, WritableSignal } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { LoginRequest } from '../../models/loginRequest.model';
import { AuthService } from '../../../../shared/services/authService/auth.service';
import { LoaderService } from '../../../../shared/services/loaderService/loader.service';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { finalize } from 'rxjs';
import { TranslateMenuComponent } from '../../../../shared/components/translateMenu/translateMenu.component';
import { TranslateService } from '../../../../core/internationalization/translate.service';

@Component({
    selector: 'app-login-page',
    imports: [SharedImportsModule, TranslateMenuComponent],
    templateUrl: './login.component.html',
    styleUrl: './login.component.scss',
})
export class LoginPage {
    private readonly formBuilder: FormBuilder = inject(FormBuilder);
    private readonly authService: AuthService = inject(AuthService);
    private readonly navigationService: NavigationService = inject(NavigationService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly loaderService: LoaderService = inject(LoaderService);
    private readonly translateService: TranslateService = inject(TranslateService);

    validationService: ValidationService = inject(ValidationService);
    error: WritableSignal<string[] | null> = signal(null);
    isLoading: WritableSignal<boolean> = signal(false);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    private readonly profileForm = this.formBuilder.group({
        email: new FormControl('', [
            Validators.required,
            Validators.pattern('^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+.[a-zA-Z]{2,}$'),
        ]),
        password: new FormControl('', [Validators.required]),
    });

    submitForm(): void {
        this.isLoading.set(true);

        if (!this.profileForm.value.email || !this.profileForm.value.password) {
            this.isLoading.set(false);
            return;
        }

        const loginRequest: LoginRequest = {
            email: this.profileForm.value.email,
            password: this.profileForm.value.password,
        };

        this.authService.login(loginRequest)
        .pipe(finalize(() => this.isLoading.set(false)))
        .subscribe({
            next: (response) => {
                if (response?.success && response.data) {
                    this.error.set(null);
                    this.localStorageService.setUserCredentials(response.data);
                    this.navigationService.redirectAfterLogin();
                } else {
                    this.profileForm.get('password')?.reset();
                    response.errors = response.errors.map((x) =>
                        this.translateService.translate(x)
                    );
                    this.error.set(response.errors);
                }
            },
            error: () => {
            }
        });
    }

    get form(): FormGroup {
        return this.profileForm;
    }

    get email(): AbstractControl | null {
        return this.profileForm.get('email');
    }

    get password(): AbstractControl | null {
        return this.profileForm.get('password');
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    goToResetPassword(): void {
        this.navigationService.goToResetPassword();
    }

    goToSignup(): void {
        this.navigationService.goToSignup();
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
    }
}
