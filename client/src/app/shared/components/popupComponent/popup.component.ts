import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { SharedImportsModule } from '../../modules/sharedImports.module';
import { ValidationService } from '../../services/validation/validation.service';
import { NavigationService } from '../../../core/services/navigation.service';
import { AuthService } from '../../services/authService/auth.service';

@Component({
    selector: 'app-popup',
    imports: [
        SharedImportsModule,
    ],
    templateUrl: './popup.component.html',
    styleUrl: './popup.component.scss',
})
export class PopupComponent {
    private dialogRef: MatDialogRef<PopupComponent> = inject(MatDialogRef<PopupComponent>);
    data = inject<{ title: string; message: string }>(MAT_DIALOG_DATA);

    public fb: FormBuilder = inject(FormBuilder);
    public authService: AuthService = inject(AuthService);
    public dialog: MatDialog = inject(MatDialog);
    public readonly validationService: ValidationService = inject(ValidationService);
    public readonly navigationService: NavigationService = inject(NavigationService);

    public form = this.fb.group({
        email: [
            '',
            [
                Validators.required,
                Validators.pattern('^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+.[a-zA-Z]{2,}$'),
            ],
        ],
    });

    close() {
        this.dialogRef.close();
    }
}
