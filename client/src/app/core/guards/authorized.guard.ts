import { CanActivateFn } from '@angular/router';
import { NavigationService } from '../services/navigation.service';
import { inject } from '@angular/core';
import { LocalStorageService } from '../../shared/services/localStorage/localStorage.service';

export const authorizedGuard: CanActivateFn = (route, state) => {
    const router: NavigationService = inject(NavigationService);
    const localStorageService: LocalStorageService = inject(LocalStorageService);

    if (!localStorageService.isLoggedIn()) {
        router.goToLogin();
        return false;
    }

    return true;
};
