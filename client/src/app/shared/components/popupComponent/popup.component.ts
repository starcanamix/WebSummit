import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { SharedImportsModule } from '../../modules/sharedImports.module';
import { ValidationService } from '../../services/validation/validation.service';
import { NavigationService } from '../../../core/services/navigation.service';
import { AuthService } from '../../services/authService/auth.service';

@Component({
    selector: 'app-popup',
    imports: [SharedImportsModule],
    templateUrl: './popup.component.html',
    styleUrl: './popup.component.scss',
})
export class PopupComponent implements OnInit {
    dialogRef: MatDialogRef<PopupComponent> = inject(MatDialogRef<PopupComponent>);
    data = inject<{ title: string; message: string }>(MAT_DIALOG_DATA);

    fb: FormBuilder = inject(FormBuilder);
    authService: AuthService = inject(AuthService);
    dialog: MatDialog = inject(MatDialog);
    readonly validationService: ValidationService = inject(ValidationService);
    readonly navigationService: NavigationService = inject(NavigationService);

    protected form!: FormGroup;

    ngOnInit(): void {
        this.form = this.fb.group({
            email: [
                '',
                [
                    Validators.required,
                    Validators.pattern('^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+.[a-zA-Z]{2,}$'),
                ],
            ],
        });
    }

    close() {
        this.dialogRef.close();
    }
}
