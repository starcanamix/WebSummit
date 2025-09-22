import { LocalStorageService } from './../../../../shared/services/localStorage/localStorage.service';
import { ValidationService } from '../../../../shared/services/validation/validation.service';
import { Component, inject, Signal, signal, WritableSignal } from '@angular/core';
import {
    AbstractControl,
    FormBuilder,
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { MatFormField, MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { NavigationService } from '../../../../core/services/navigation.service';
import { LoginRequest } from '../../models/loginRequest.model';
@Component({
    selector: 'app-login-page',
    imports: [MatInputModule, MatButtonModule, MatFormField, CommonModule, ReactiveFormsModule],
    templateUrl: './login.component.html',
    styleUrl: './login.component.scss',
})
export class LoginPage {
    private readonly formBuilder: FormBuilder = inject(FormBuilder);
    private readonly authService: AuthService = inject(AuthService);
    private readonly router: NavigationService = inject(NavigationService);
    private readonly validationService: ValidationService = inject(ValidationService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);

    private readonly isCredentialsValid: WritableSignal<boolean> = signal(true);

    private readonly profileForm = this.formBuilder.group({
        email: new FormControl('', [
            Validators.required,
            Validators.pattern('^[^@\\s]+@inovatec+\\.(ca)$'),
        ]),
        password: new FormControl('', [Validators.required]),
    });

    submitForm(): void {
        if (!this.profileForm.value.email || !this.profileForm.value.password) {
            return;
        }

        const loginRequest: LoginRequest = {
            email: this.profileForm.value.email,
            password: this.profileForm.value.password,
        };

        this.authService.login(loginRequest).subscribe({
            next: (response) => {
                if (response?.success && response.data) {
                    this.isCredentialsValid.set(true);
                    this.localStorageService.setUserCredentials(response.data);
                    this.router.goToHome();
                } else {
                    this.profileForm.get('password')?.reset();
                    this.isCredentialsValid.set(false);
                }
            },
        });
    }

    get validation(): ValidationService {
        return this.validationService;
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

    get credentialsValid(): Signal<boolean> {
        return this.isCredentialsValid;
    }

    toHome() {
        this.router.goToHome();
    }
}
