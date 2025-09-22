import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../../core/services/navigation.service';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';

@Component({
  selector: 'app-header',
  imports: [MatButtonModule, MatDividerModule, MatIconModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {

    private readonly router : NavigationService = inject(NavigationService);
    private readonly localStorage : LocalStorageService = inject(LocalStorageService);

    logout()
    {
        this.localStorage.logout();
        this.router.goToLogin();
    }

    toHome()
    {
        this.router.goToHome();
    }

    isLoggedIn()
    {
        return this.localStorage.isLoggedIn();
    }

    toLogin()
    {
        this.router.goToLogin();
    }
}
