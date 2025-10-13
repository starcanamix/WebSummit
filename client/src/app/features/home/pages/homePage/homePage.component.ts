import {
    ChangeDetectionStrategy,
    Component,
    DestroyRef,
    inject,
    OnInit,
    signal,
    WritableSignal,
} from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { AgendaService } from '../../../../shared/services/agendaService/agenda.service';
import { Response } from '../../../../shared/models/response.model';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { DEFAULT_LANGUAGE } from '../../../../core/internationalization/translocoLangs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
    selector: 'app-homePage.component',
    imports: [SharedImportsModule],
    templateUrl: './homePage.component.html',
    styleUrl: './homePage.component.scss',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomePageComponent implements OnInit {
    private readonly translateService: TranslateService = inject(TranslateService);
    private readonly agendaService: AgendaService = inject(AgendaService);
    readonly panelOpenState = signal(false);
    public ready: WritableSignal<boolean> = signal(false);
    public notFound: WritableSignal<boolean> = signal(false);
    private destroyRef = inject(DestroyRef);

    agenda: AgendaDTO[] | null | undefined;
    scrollToSection() {
        const element = document.getElementById('agenda');
        if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
        }
    }

    ngOnInit(): void {
        this.getAgenda();
        this.translateService.languageChanges$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(() => {
                this.ready.set(false);
                this.notFound.set(false);
                this.getAgenda();
            });
    }

    getAgenda(): void {
        const lang = this.translateService.getLanguage() ?? DEFAULT_LANGUAGE;
        this.agendaService.getAgenda(lang).subscribe({
            next: (response: Response<AgendaDTO[]>) => {
                if (response.success) {
                    this.agenda = response.data;
                    if (this.agenda) this.grouped = this.groupAgendasByDay(this.agenda);
                    this.ready.set(true);
                } else {
                    this.notFound.set(true);
                }
            },
        });
    }

    grouped!: Map<string, AgendaDTO[]> | null;

    groupAgendasByDay(agendas: AgendaDTO[]): Map<string, AgendaDTO[]> {
        const grouped = new Map<string, AgendaDTO[]>();

        agendas.forEach((item) => {
            const date = new Date(item.event_Time_Start);
            const dayKey = date.toISOString().split('T')[0];
            if (!grouped.has(dayKey)) {
                grouped.set(dayKey, []);
            }
            grouped.get(dayKey)!.push(item);
        });

        return grouped;
    }

    getColor(index: number): string {
        const hue = 200;
        const saturation = 90;
        const lightness = 30 + ((index * 15) % 100);
        return `hsl(${hue}, ${saturation}%, ${lightness}%)`;
    }
}
