import { Component, inject, OnInit } from '@angular/core';
import { SharedImportsModule } from '../../modules/sharedImports.module';
import { TranslateService } from '../../../core/internationalization/translate.service';
import { ValidationService } from '../../services/validation/validation.service';
import {
    AVAILABLE_LANGUAGES,
    DEFAULT_LANGUAGE,
} from '../../../core/internationalization/translocoLangs';

@Component({
    selector: 'app-translate-menu',
    imports: [
        SharedImportsModule,
    ],
    templateUrl: './translateMenu.component.html',
    styleUrl: './translateMenu.component.scss',
})
export class TranslateMenuComponent implements OnInit {
    private readonly translateService: TranslateService = inject(TranslateService);
    validationService: ValidationService = inject(ValidationService);
    activeLang!: string;
    availableLangs = AVAILABLE_LANGUAGES;

    ngOnInit(): void {
        this.activeLang = this.translateService.getLanguage() || DEFAULT_LANGUAGE;
    }

    onLangChange(lang: string): void {
        this.translateService.changeLanguage(lang);
        this.activeLang = lang;
    }
}
