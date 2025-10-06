import { CanActivateFn } from '@angular/router';
import { NavigationService } from '../services/navigation.service';
import { inject } from '@angular/core';
import { AuthService } from '../../shared/services/authService/auth.service';

export function roleGuard(allowedRoles: string[]): CanActivateFn {
    return () => {
        const navigationService: NavigationService = inject(NavigationService);
        const authService: AuthService = inject(AuthService);

        const user = authService.getCurrentUser();
        if (user && allowedRoles.includes(user.role)) {
            return true;
        }

        navigationService.goToForbidden();
        return false;
    };
}
