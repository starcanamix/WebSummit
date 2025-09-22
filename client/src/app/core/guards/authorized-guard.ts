import { CanActivateFn } from '@angular/router';
import { NavigationService } from '../services/navigation.service';
import { inject } from '@angular/core';

export const authorizedGuard: CanActivateFn = (route, state) => {
    const router: NavigationService = inject(NavigationService);
    if(!localStorage.getItem("Jwt-token"))
    {
        router.goToLogin();
        return false;
    }
    return true;
};
