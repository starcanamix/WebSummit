import { NavigationService } from './../../../../../core/services/navigation.service';
import { Component, inject, signal, WritableSignal} from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ValidationService } from '../../../../../shared/services/validation/validation.service';
import { AuthService } from '../../../../../shared/services/authService/auth.service';
import { LoaderService } from '../../../../../shared/services/loaderService/loader.service';
import { SharedImportsModule } from '../../../../../shared/modules/sharedImports.module';
import { PopupComponent } from '../../../../../shared/components/popupComponent/popup.component';

@Component({
  selector: 'app-reset-password',
  imports: [SharedImportsModule],
  templateUrl: './forgotPassword.component.html',
  styleUrl: './forgotPassword.component.scss'
})
export class ForgotPasswordComponent {
    public fb: FormBuilder = inject(FormBuilder);
    public authService: AuthService = inject(AuthService);
    public dialog: MatDialog = inject(MatDialog);
    public readonly validationService: ValidationService = inject(ValidationService)
    public readonly navigationService: NavigationService = inject(NavigationService);
    public loaderService: LoaderService = inject(LoaderService);

    isLoading: WritableSignal<boolean> = signal(false);

    public form = this.fb.group({
       email: ['', [Validators.required,  Validators.pattern('^[^@\\s]+@inovatec+\\.(ca)$')]],
    });

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }

    submit() {
        this.isLoading.set(true);

        if(this.form.valid && this.form.value.email) {
            this.authService.requestPasswordReset(this.form.value.email).subscribe((res) => {
                const popupData = res.success
                ? {
                    title: "Email Sent",
                    message: res.data,
                }
                : {
                    title: "Request Denied",
                    message: res.errors,
                }

                this.dialog.open(PopupComponent, {
                    data: popupData
                }).afterClosed().subscribe(() => {
                    this.navigationService.goToLogin();
                });
                this.isLoading.set(false);
            })
        }
    }

    goToLogin(): void {
        this.navigationService.goToLogin();
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    get email() {
        return this.form.get('email');
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
    }
}
