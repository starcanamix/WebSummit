import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { SharedImportsModule } from '../../modules/sharedImports.module';

@Component({
    selector: 'app-confirmation-dialog',
    imports: [
        SharedImportsModule,
    ],
    templateUrl: './confirmationDialog.component.html',
    styleUrl: './confirmationDialog.component.scss',
})
export class ConfirmationDialogComponent {
    public dialogRef: MatDialogRef<ConfirmationDialogComponent> = inject(MatDialogRef);
    data = inject<{ title: string; message: string }>(MAT_DIALOG_DATA);

    onYesClick(): void {
        this.dialogRef.close(true);
    }

    onNoClick(): void {
        this.dialogRef.close(false);
    }
}
