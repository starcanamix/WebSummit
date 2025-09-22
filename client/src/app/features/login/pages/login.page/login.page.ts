import { ValidationService } from './../../../../shared/services/validation/validation.service';
import { Component, inject, Signal, signal, WritableSignal } from '@angular/core';
import {
    AbstractControl,
    FormBuilder,
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { LoginRequest } from '../../models/loginResponse.model';
import { AuthService } from '../../services/auth.service';
import { MatFormField, MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { NavigationService } from './../../../../core/services/navigation.service';
@Component({
    selector: 'app-login-page',
    imports: [MatInputModule, MatButtonModule, MatFormField, CommonModule, ReactiveFormsModule],
    templateUrl: './login.page.html',
    styleUrl: './login.page.scss',
})
export class LoginPage {
    private readonly formBuilder: FormBuilder = inject(FormBuilder);
    private readonly authService: AuthService = inject(AuthService);
    private readonly router: NavigationService = inject(NavigationService);
    public readonly validationService: ValidationService = inject(ValidationService);

    public readonly isCredentialsValid: WritableSignal<boolean> = signal(true);

    private readonly profileForm = this.formBuilder.group({
        email: new FormControl('', [
            Validators.required,
            Validators.pattern('^[^@\\s]+@inovatec+\\.(ca)$'),
        ]),
        password: new FormControl('', [Validators.required]),
    });

    submitForm() {
        if (!this.profileForm.value.email || !this.profileForm.value.password) {
            return;
        }

        const loginRequest: LoginRequest = {
            email: this.profileForm.value.email,
            password: this.profileForm.value.password,
        };

        this.authService.login(loginRequest).subscribe({
            next: (response) => {
                if (response?.success) {
                    this.isCredentialsValid.set(true);
                    this.router.goToHome();
                } else {
                    this.profileForm.get('password')?.reset();
                    this.isCredentialsValid.set(false);
                }
            },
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
        this.router.goToHome();
    }
}
