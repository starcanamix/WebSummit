import { CanActivateFn } from '@angular/router';
import { NavigationService } from '../services/navigation.service';
import { inject } from '@angular/core';

export const unauthorizedGuard: CanActivateFn = (route, state) => {
    const router: NavigationService = inject(NavigationService);
    if(localStorage.getItem("Jwt-token"))
    {
        router.goToHome();
        return false;
    }
    return true;
};
