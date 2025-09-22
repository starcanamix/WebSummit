import { Component, inject, Signal, signal } from '@angular/core';
import { NavigationService } from '../../../../core/services/navigation.service';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';

@Component({
    selector: 'app-header',
    imports: [MatButtonModule, MatDividerModule, MatIconModule],
    templateUrl: './header.component.html',
    styleUrl: './header.component.scss',
})
export class HeaderComponent {
    private readonly router: NavigationService = inject(NavigationService);
    private readonly localStorageService : LocalStorageService = inject(LocalStorageService);

    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    logout(): void {
        this.localStorageService.logout();
        this.router.goToLogin();
    }

    goToHome(): void {
        this.router.goToHome();
    }

    goToLogin(): void {
        this.router.goToLogin();
    }
}
