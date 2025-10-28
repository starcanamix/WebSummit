import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthService } from '../../../services/authService/auth.service';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ValidationService } from '../../../services/validation/validation.service';
import { NavigationService } from '../../../../core/services/navigation.service';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-popup',
  imports: [MatIconModule, MatDialogModule, MatButtonModule],
  templateUrl: './popup.component.html',
  styleUrl: './popup.component.scss'
})
export class PopupComponent {
    private dialogRef: MatDialogRef<PopupComponent> = inject(MatDialogRef<PopupComponent>);
    data = inject<{ title: string; message: string }>(MAT_DIALOG_DATA);

    public fb: FormBuilder = inject(FormBuilder);
    public authService: AuthService = inject(AuthService);
    public dialog: MatDialog = inject(MatDialog);
    public readonly validationService: ValidationService = inject(ValidationService)
    public readonly navigationService: NavigationService = inject(NavigationService);

    public form = this.fb.group({
       email: ['', [Validators.required,  Validators.pattern('^[^@\\s]+@inovatec+\\.(ca)$')]],
    });

    close() {
    this.dialogRef.close();
    this.navigationService.goToLogin();
  }

}
