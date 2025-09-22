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

    public isPattern(x?: AbstractControl | null): boolean {
        if (x?.errors?.['pattern']) {
            return true;
        }

        return false;
    }
}
