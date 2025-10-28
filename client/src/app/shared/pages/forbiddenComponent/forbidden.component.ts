import { NavigationService } from './../../../core/services/navigation.service';
import { Component, inject } from '@angular/core';

@Component({
  selector: 'app-forbidden.component',
  imports: [],
  templateUrl: './forbidden.component.html',
  styleUrl: './forbidden.component.scss'
})
export class ForbiddenComponent {
    public navigationService: NavigationService = inject(NavigationService);

    goToGome(): void {
        this.navigationService.goToHome();
    }
}
