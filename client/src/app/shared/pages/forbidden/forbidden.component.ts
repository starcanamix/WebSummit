import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../core/services/navigation.service';

@Component({
    selector: 'app-forbidden',
    imports: [],
    templateUrl: './forbidden.component.html',
    styleUrl: './forbidden.component.scss',
})
export class ForbiddenComponent {
    private readonly navigationService: NavigationService = inject(NavigationService);

    goToHome(): void {
        this.navigationService.goToHome();
    }
}
