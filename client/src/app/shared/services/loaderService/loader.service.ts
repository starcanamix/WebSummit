import { EffectRef, Injectable, Signal, effect, inject } from '@angular/core';
import { LoaderComponent } from '../../components/loaderComponent/loader.component';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';

@Injectable({ providedIn: 'root' })
export class LoaderService {
    private readonly dialog = inject(MatDialog);
    private dialogRef: MatDialogRef<LoaderComponent> | null = null;
    private effectRef: EffectRef | null = null;

    public connectToSignal(loadingSignal: Signal<boolean>): void {
        this.effectRef?.destroy();
        effect(() => {
            loadingSignal() ? this.show() : this.hide();
        });
    }

    public disconnect(): void {
        this.effectRef?.destroy();
        this.effectRef = null;
    }

    private show(): void {
        if (!this.dialogRef) {
            this.dialogRef = this.dialog.open(LoaderComponent, {
                disableClose: true,
                panelClass: 'transparent-dialog',
                backdropClass: 'transparent-backdrop',
            });
        }
    }

    private hide(): void {
        if (this.dialogRef) {
            this.dialogRef.close();
            this.dialogRef = null;
        }
    }
}
