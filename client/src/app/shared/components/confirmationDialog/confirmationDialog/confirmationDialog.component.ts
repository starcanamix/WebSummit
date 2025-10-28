import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-confirmation-dialog',
  imports: [MatDialogModule, MatButtonModule],
  templateUrl: './confirmationDialog.component.html',
  styleUrl: './confirmationDialog.component.scss'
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
