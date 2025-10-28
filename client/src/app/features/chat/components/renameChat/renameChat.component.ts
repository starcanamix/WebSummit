import { Component, inject, OnInit } from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { MatDialogRef } from '@angular/material/dialog';
import { AbstractControl, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';

@Component({
    selector: 'app-rename-chat',
    imports: [SharedImportsModule],
    templateUrl: './renameChat.component.html',
    styleUrl: './renameChat.component.scss',
})
export class RenameChatComponent implements OnInit {
    dialogRef: MatDialogRef<RenameChatComponent> = inject(MatDialogRef);

    private readonly fb: FormBuilder = inject(FormBuilder);

    protected renameForm!: FormGroup;

    ngOnInit(): void {
        this.renameForm = this.fb.group({
            chatName: new FormControl('', [Validators.required]),
        });
    }

    renameChat(): void {
        this.dialogRef.close(this.chatName?.value);
    }

    close() {
        this.dialogRef.close(null);
    }

    get chatName(): AbstractControl | null {
        return this.renameForm.get('chatName');
    }

    get form(): FormGroup {
        return this.renameForm;
    }
}
