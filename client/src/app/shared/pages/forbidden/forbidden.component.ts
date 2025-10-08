import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../core/services/navigation.service';
import { SharedImportsModule } from '../../modules/sharedImports.module';

@Component({
    selector: 'app-forbidden',
    imports: [
        SharedImportsModule,
    ],
    templateUrl: './forbidden.component.html',
    styleUrl: './forbidden.component.scss',
})
export class ForbiddenComponent {
    private readonly navigationService: NavigationService = inject(NavigationService);

    goToHome(): void {
        this.navigationService.goToHome();
    }
}
