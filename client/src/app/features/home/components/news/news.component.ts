import { LoaderService } from './../../../../shared/services/loaderService/loader.service';
import { NewsService } from './../../../../shared/services/newsService/news.service';
import { Component, ElementRef, inject, signal, ViewChild, WritableSignal } from '@angular/core';
import { News } from '../../../../shared/models/news.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { environment } from '../../../../../environments/environment';
import { MatDialog } from '@angular/material/dialog';
import { NewsDetailsComponent } from '../newsDetails/newsDetails.component';
import { NewsConstants } from '../../../../shared/constants/news.constants';

@Component({
    selector: 'app-news',
    imports: [SharedImportsModule],
    templateUrl: './news.component.html',
    styleUrl: './news.component.scss',
})
export class NewsComponent {
    @ViewChild('slider', { static: false }) sliderRef!: ElementRef<HTMLDivElement>;

    newsService: NewsService = inject(NewsService);
    loaderService: LoaderService = inject(LoaderService);
    dialog: MatDialog = inject(MatDialog);

    isLoading: WritableSignal<boolean> = signal<boolean>(false);
    newsList: WritableSignal<News[]> = signal<News[]>([]);

    protected startX!: number;
    protected scrolledLeft!: number;
    protected currentOffset!: number;
    protected visibleWidth!: number;
    protected totalCards!: number;
    protected lastX!: number;
    protected cardWidth!: number;
    protected gap!: number;
    protected isDown!: boolean;
    protected isDragging!: boolean;
    protected transformStyle: WritableSignal<string> = signal<string>('translateX(0px)');
    strapiBaseUrl = environment.STRAPI_URL;

    ngAfterViewChecked(): void {
        if (!this.sliderRef?.nativeElement) {
            return;
        }

        this.updateVisibleWidth();

        window.addEventListener('resize', () => {
            this.updateVisibleWidth();
        });
    }

    updateVisibleWidth() {
        this.visibleWidth = window.innerWidth;

        const firstCard = this.sliderRef.nativeElement.querySelector('.news-card') as HTMLElement;
        const rect = firstCard.getBoundingClientRect();
        this.cardWidth = rect.width;

        const sliderTrack = this.sliderRef.nativeElement as HTMLElement;
        const computedStyle = window.getComputedStyle(sliderTrack);
        const gapValue = computedStyle.getPropertyValue('gap');

        this.gap = parseInt(gapValue.replace('px', ''), 10);
        const newMaxOffset = this.maxOffset;

        if (this.currentOffset < newMaxOffset) {
            this.currentOffset = newMaxOffset;
        }

        this.transformStyle.set(`translateX(${this.currentOffset}px)`);
    }

    ngOnInit() {
        this.isLoading.set(true);
        this.startX = 0;
        this.scrolledLeft = 0;
        this.currentOffset = 0;
        this.visibleWidth = 0;
        this.totalCards = 0;
        this.lastX = 0;
        this.cardWidth = 0;
        this.isDown = false;
        this.isDragging = false;

        this.newsService.getNews().subscribe((res) => {
            if (res.success && res.data) {
                const sortedNews = res.data.sort((a, b) => {
                    return new Date(b.publishTime).getTime() - new Date(a.publishTime).getTime();
                });

                this.newsList.set(sortedNews);
                this.totalCards = this.newsList().length;
                this.isLoading.set(false);
            }
        });
    }

    openNewsDetails(news: News): void {
        this.dialog.open(NewsDetailsComponent, {
            data: {
                news,
            },
        });
    }

    getPicture(news: News): string {
        let url = NewsConstants.defaultPictureUrl;
        if (news?.picture?.url ?? false) {
            url = `${environment.STRAPI_URL}${news.picture.url}`;
        }

        return url;
    }

    onMouseDown(event: MouseEvent) {
        this.isDragging = true;
        this.lastX = event.pageX;
    }

    onMouseUp() {
        this.isDragging = false;
    }

    onMouseLeave() {
        this.isDragging = false;
    }

    get maxOffset(): number {
        const totalWidth = this.totalCards * (this.cardWidth + this.gap);
        return Math.min(0, this.visibleWidth - totalWidth - this.cardWidth / 4);
    }

    onMouseMove(event: MouseEvent) {
        if (!this.isDragging) return;

        const deltaX = event.pageX - this.lastX;
        this.lastX = event.pageX;

        let newOffset = this.currentOffset + deltaX;

        newOffset = Math.min(0, newOffset);
        newOffset = Math.max(this.maxOffset, newOffset);

        this.currentOffset = newOffset;
        this.transformStyle.set(`translateX(${this.currentOffset}px)`);
    }

    scrollLeft() {
        this.currentOffset = Math.min(this.currentOffset + this.cardWidth + this.gap, 0);
        this.transformStyle.set(`translateX(${this.currentOffset}px)`);
    }

    scrollRight() {
        this.currentOffset = Math.max(this.currentOffset - this.cardWidth - this.gap, this.maxOffset);
        this.transformStyle.set(`translateX(${this.currentOffset}px)`);
    }
}
