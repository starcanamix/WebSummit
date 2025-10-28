import { LocalStorageService } from './../../shared/services/localStorage/localStorage.service';
import { CanActivateFn } from '@angular/router';
import { NavigationService } from '../services/navigation.service';
import { inject } from '@angular/core';

export function roleGuard(allowedRoles: string[]): CanActivateFn {
    return (route, state) => {
        const navigationService: NavigationService = inject(NavigationService);
        const localStorageService: LocalStorageService = inject(LocalStorageService);

        const userRole: string = localStorageService.getUserRole();
        if (userRole && allowedRoles.includes(userRole)) {
            return true;
        }

        navigationService.goToForbidden();
        return false;
    };
}
