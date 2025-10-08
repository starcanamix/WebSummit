import { Injectable, inject } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { Subscription } from 'rxjs';
import { TranslateService } from '../../../core/internationalization/translate.service';

@Injectable({
    providedIn: 'root',
})
export class CustomMatPaginatorIntl extends MatPaginatorIntl {
    private langChangeSub: Subscription;
    private translateService: TranslateService = inject(TranslateService);

    constructor() {
        super();

        this.langChangeSub = this.translateService.isReady$.subscribe(() => {
            this.translateLabels();
            this.changes.next();
        });

        this.langChangeSub.add(
            this.translateService.languageChanges$.subscribe(() => {
                this.translateLabels();
                this.changes.next();
            })
        );
    }

    translateLabels() {
        this.itemsPerPageLabel = this.translateService.translate('itemsPerPage');
        this.nextPageLabel = this.translateService.translate('nextPage');
        this.previousPageLabel = this.translateService.translate('previousPage');
        this.firstPageLabel = this.translateService.translate('firstPage');
        this.lastPageLabel = this.translateService.translate('lastPage');

        this.getRangeLabel = (page: number, pageSize: number, length: number) => {
            if (length === 0 || pageSize === 0) {
                return this.translateService.translateObject('rangeLabelEmpty', { length });
            }
            const startIndex = page * pageSize;
            const endIndex = Math.min(startIndex + pageSize, length);
            return this.translateService.translateObject('rangeLabel', {
                start: startIndex + 1,
                end: endIndex,
                length,
            });
        };
    }

    ngOnDestroy() {
        this.langChangeSub.unsubscribe();
    }
}
