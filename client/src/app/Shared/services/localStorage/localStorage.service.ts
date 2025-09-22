import { Injectable } from '@angular/core';
import { LocalStorageConstants } from '../../constants/localStorageConstants';
import { LoginResponse } from '../../../features/login/models/loginResponse.model';

@Injectable({
    providedIn: 'root',
})
export class LocalStorageService {
    setUserCredentials(userData: LoginResponse): void {
        localStorage.setItem(LocalStorageConstants.jwt, userData.token);
        localStorage.setItem(LocalStorageConstants.userData, JSON.stringify(userData.user));
    }

    isLoggedIn(): boolean {
        if (localStorage.getItem('Jwt-token')) {
            return true;
        }
        return false;
    }

    logout(): void {
        localStorage.removeItem('Jwt-token');
        localStorage.clear();
    }
}
