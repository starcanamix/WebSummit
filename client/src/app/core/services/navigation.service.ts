import { inject, Injectable } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Injectable({
    providedIn: 'root',
})
export class NavigationService {
    private readonly router: Router = inject(Router);
    private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);

    goToHome(): void {
        this.router.navigate(['home']);
    }

    goToLogin(): void {
        this.router.navigate(['login']);
    }

    goToLoginWithReturnUrl(): void {
        this.router.navigate(['login'], { queryParams: { returnUrl: this.router.url } });
    }

    goToForbidden(): void {
        this.router.navigate(['forbidden']);
    }

    goToErrorPage(): void {
        this.router.navigate(['error']);
    }

    redirectAfterLogin(): void {
        const returnUrl = this.activatedRoute.snapshot.queryParams['returnUrl'] || 'home';
        this.router.navigate([returnUrl]);
    }
}
