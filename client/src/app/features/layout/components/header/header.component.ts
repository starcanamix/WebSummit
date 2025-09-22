import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../../core/services/navigation.service';

@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {

    private readonly router : NavigationService = inject(NavigationService)

    toLogin()
    {
        this.router.goToLogin();
    }
}
