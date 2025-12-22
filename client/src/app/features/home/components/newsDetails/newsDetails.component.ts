import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { News } from '../../../../shared/models/news.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { environment } from '../../../../../environments/environment';
import { NewsConstants } from '../../../../shared/constants/news.constants';

@Component({
    selector: 'app-news-details',
    imports: [SharedImportsModule],
    templateUrl: './newsDetails.component.html',
    styleUrl: './newsDetails.component.scss',
})
export class NewsDetailsComponent {
    private dialogRef: MatDialogRef<NewsDetailsComponent> = inject(MatDialogRef<NewsDetailsComponent>);
    data = inject<{ news: News }>(MAT_DIALOG_DATA);

    getPicture(): string {

        let url = NewsConstants.defaultPictureUrl;
        if (this.data.news?.picture?.url ?? false) {
            url = `${environment.STRAPI_URL}${this.data.news.picture.url}`;
        }

        return url;
    }

    close(): void {
        this.dialogRef.close();
    }
}
