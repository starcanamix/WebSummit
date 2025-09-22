import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({
    providedIn: 'root',
})
export class NavigationService {
    private readonly router: Router = inject(Router);

  goToHome(): void
  {
    this.router.navigate(["home"]);
  }

  goToLogin(): void
  {
    this.router.navigate(["login"]);
  }
}
