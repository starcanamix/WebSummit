import { DEFAULT_LANGUAGE } from './translocoLangs';
import { inject, Injectable } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';
import { LocalStorageService } from '../../shared/services/localStorage/localStorage.service';
import { BehaviorSubject } from 'rxjs';

@Injectable({
    providedIn: 'root',
})
export class TranslateService {
    private readonly translocoService: TranslocoService = inject(TranslocoService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);

    private languageChangeSubject = new BehaviorSubject<string>(
        this.getLanguage() ?? DEFAULT_LANGUAGE
    );
    languageChanges$ = this.languageChangeSubject.asObservable();

    private isReadySubject = new BehaviorSubject<boolean>(false);
    isReady$ = this.isReadySubject.asObservable();

    constructor() {
        this.translocoService.setDefaultLang(DEFAULT_LANGUAGE);
        const lang = this.getLanguage() ?? DEFAULT_LANGUAGE;
        this.translocoService.setActiveLang(lang);

        this.translocoService.load(lang).subscribe(() => {
            this.isReadySubject.next(true);
            this.languageChangeSubject.next(lang);
        });
    }

    changeLanguage(lang: string): void {
        this.translocoService.setActiveLang(lang);

        this.translocoService.load(lang).subscribe(() => {
            this.localStorageService.changeLanguage(lang);
            this.languageChangeSubject.next(lang);
        });
    }

    getLanguage(): string | null {
        return this.localStorageService.getLanguage();
    }

    translate(trans: string): string {
        return this.translocoService.translate(trans);
    }

    translateObject(key: string, params: Record<string, any>): string {
        return this.translocoService.translate(key, params);
    }
}
