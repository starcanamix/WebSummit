import { Component, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest } from '../../models/loginResponse.model';
import { AuthService } from '../../services/auth.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatFormField, MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { NavigationService } from '../../../../core/services/navigation.service';

@Component({
  selector: 'app-login-page',
  imports: [
    MatInputModule,
    MatButtonModule,
    MatFormField,
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './login.page.html',
  styleUrl: './login.page.scss'
})

export class LoginPage {
  private readonly formBuilder: FormBuilder = inject(FormBuilder);
  private readonly authService: AuthService = inject(AuthService);
  private readonly snackBar: MatSnackBar = inject(MatSnackBar);
  private readonly router: NavigationService = inject(NavigationService);

  private readonly profileForm = this.formBuilder.group({
      email: new FormControl("", [Validators.required, Validators.pattern('^[^@\\s]+@inovatec+\\.(ca)$')]),
      password: new FormControl("", [Validators.required])
    });

  submitForm() {
    if(!this.profileForm.value.email || !this.profileForm.value.password) {
      return;
    }

    const loginRequest: LoginRequest = {
      email: this.profileForm.value.email,
      password: this.profileForm.value.password
    };


    this.authService.login(loginRequest).subscribe({
      next: response => {
        if (response?.success) {
        this.snackBar.open('Successfully logged in', 'Close', {
        duration: 3000,
        horizontalPosition: 'center',
        verticalPosition: 'top'
        });
        this.router.goToHome();
        } else {
        this.snackBar.open('Invalid credentials', 'Close', {
          duration: 3000,
          horizontalPosition: 'center',
          verticalPosition: 'top'
        });}
      }
    })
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
}
