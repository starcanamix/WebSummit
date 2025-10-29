import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TranslateService } from './core/internationalization/translate.service';
import { DEFAULT_LANGUAGE } from './core/internationalization/translocoLangs';
import { NotificationService } from './shared/services/notificationService/notification.service';
@Component({
    selector: 'app-root',
    imports: [RouterOutlet],
    templateUrl: './app.html',
    styleUrl: './app.css',
})
export class App {
    private readonly translateService: TranslateService = inject(TranslateService);

    constructor() {
        this.translateService.changeLanguage(this.translateService.getLanguage() ?? DEFAULT_LANGUAGE);
    }
}
