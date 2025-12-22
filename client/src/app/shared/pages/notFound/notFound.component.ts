import { Component, inject } from '@angular/core';
import { NavigationService } from '../../../core/services/navigation.service';
import { SharedImportsModule } from '../../modules/sharedImports.module';

@Component({
    selector: 'app-not-found',
    imports: [SharedImportsModule],
    templateUrl: './notFound.component.html',
    styleUrl: './notFound.component.scss',
})
export class NotFoundComponent {
    private readonly navigationService: NavigationService = inject(NavigationService);

    goToHome(): void {
        this.navigationService.goToHome();
    }
}
