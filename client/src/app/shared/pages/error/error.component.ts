import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../core/services/navigation.service';

@Component({
  selector: 'app-error',
  imports: [],
  templateUrl: './error.component.html',
  styleUrl: './error.component.scss'
})
export class ErrorComponent {
    private readonly navigationService: NavigationService = inject(NavigationService);

    goToHome(): void {
        this.navigationService.goToHome();
    }
}
