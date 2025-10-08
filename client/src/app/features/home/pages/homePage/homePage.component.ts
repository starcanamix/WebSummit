import { Component, inject } from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { TranslateService } from '../../../../core/internationalization/translate.service';

@Component({
    selector: 'app-homePage.component',
    imports: [
        SharedImportsModule,
    ],
    templateUrl: './homePage.component.html',
    styleUrl: './homePage.component.scss',
})
export class HomePageComponent {
    private readonly translateService: TranslateService = inject(TranslateService);

    scrollToSection() {
        const element = document.getElementById('agenda');
        if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
        }
    }

    agenda = [
        { time: '09:00h', title: 'WELCOME!', desc: 'Welcome to all guests.' },
        { time: '10:00h', title: 'FIRST TOUCH!', desc: 'First announcement.' },
        { time: '10:00h', title: 'FIRST TOUCH!', desc: 'First announcement.' },

    ];
}
