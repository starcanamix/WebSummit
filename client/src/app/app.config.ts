import {
    ApplicationConfig,
    provideBrowserGlobalErrorListeners,
    provideZoneChangeDetection,
} from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideClientHydration } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { provideTransloco, translocoConfig } from '@jsverse/transloco';
import { environment } from '../environments/environment';
import { TranslocoHttpLoader } from './core/internationalization/transloco.loader';
import { AVAILABLE_LANGUAGES, DEFAULT_LANGUAGE } from './core/internationalization/translocoLangs';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { CustomMatPaginatorIntl } from './shared/services/customMatPaginatorIntl/customMatPaginatorIntl.service';

export const appConfig: ApplicationConfig = {
    providers: [
        provideBrowserGlobalErrorListeners(),
        provideZoneChangeDetection({ eventCoalescing: true }),
        provideRouter(routes),
        provideClientHydration(),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideTransloco({
            config: translocoConfig({
                availableLangs: AVAILABLE_LANGUAGES,
                defaultLang: DEFAULT_LANGUAGE,
                fallbackLang: DEFAULT_LANGUAGE,
                reRenderOnLangChange: true,
                prodMode: environment.production,
            }),
            loader: TranslocoHttpLoader,
        }),
        {
            provide: MatPaginatorIntl,
            useClass: CustomMatPaginatorIntl,
        },
    ],
};
