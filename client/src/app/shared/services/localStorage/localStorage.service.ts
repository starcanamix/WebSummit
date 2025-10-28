import { Injectable } from '@angular/core';
import { LocalStorageConstants } from '../../constants/localStorage.constants';
import { LoginResponse } from '../../../features/login/models/loginResponse.model';
import { jwtDecode } from 'jwt-decode';

@Injectable({
    providedIn: 'root',
})
export class LocalStorageService {
    setUserCredentials(userData: LoginResponse): void {
        localStorage.setItem(LocalStorageConstants.jwt, userData.token);
    }

    isLoggedIn(): boolean {
        if (localStorage.getItem(LocalStorageConstants.jwt)) {
            return true;
        }

        return false;
    }

    logout(): void {
        localStorage.removeItem(LocalStorageConstants.jwt);
    }

    getToken(): string | null {
        return localStorage.getItem(LocalStorageConstants.jwt);
    }

    getUserId(): number {
        const token = localStorage.getItem(LocalStorageConstants.jwt);

        if (token) {
            const decoded: any = jwtDecode(token);
            return Number(decoded.nameid);

        } else return 0;
    }

    getUserRole(): string {
        const token = localStorage.getItem(LocalStorageConstants.jwt);

        if (token) {
            const decoded: any = jwtDecode(token);
            return decoded.role;

        } else return "";
    }

    getAdminFilters() {
        const stored = localStorage.getItem('adminFilters');
        if(stored) return  JSON.parse(stored);
        return null;
    }

    clearAdminFilters(): any {
        localStorage.removeItem('adminFilters');
    }

    saveAdminFilters(filters: any): void {
        localStorage.setItem('adminFilters', JSON.stringify(filters));
    }

    changeLanguage(lang: string): void {
        localStorage.setItem('lang', lang);
    }

    getLanguage(): string | null {
        return localStorage.getItem('lang');
    }
}
