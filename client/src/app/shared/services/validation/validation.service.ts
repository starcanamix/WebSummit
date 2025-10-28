import { Injectable } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Injectable({
    providedIn: 'root',
})
export class ValidationService {
    public isErrorVisible(x?: AbstractControl | null): boolean {
        if (x?.invalid && (x?.dirty || x?.touched)) {
            return true;
        }

        return false;
    }

    public isRequired(x?: AbstractControl | null): boolean {
        if (x?.errors?.['required']) {
            return true;
        }

        return false;
    }

    public isPattern(control?: AbstractControl | null): boolean {
        return !!control && control.hasError('pattern') && (control.dirty || control.touched);
    }
}
