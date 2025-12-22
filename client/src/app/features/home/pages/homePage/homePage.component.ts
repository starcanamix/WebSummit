import {
    ChangeDetectionStrategy,
    Component,
    inject,
    OnInit,
    signal,
    WritableSignal,
} from '@angular/core';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { AgendaService } from '../../../../shared/services/agendaService/agenda.service';
import { Response } from '../../../../shared/models/response.model';
import { AgendaDTO } from '../../../../shared/models/agendaDTO';
import { environment } from '../../../../../environments/environment';
import { NewsComponent } from "../../components/news/news.component";
import { NavigationService } from '../../../../core/services/navigation.service';

@Component({
    selector: 'app-homePage.component',
    imports: [SharedImportsModule, NewsComponent],
    templateUrl: './homePage.component.html',
    styleUrl: './homePage.component.scss',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomePageComponent implements OnInit {
    private readonly agendaService: AgendaService = inject(AgendaService);
    private readonly navigationService: NavigationService = inject(NavigationService);

    readonly panelOpenState = signal(false);
    public ready: WritableSignal<boolean> = signal(false);
    public notFound: WritableSignal<boolean> = signal(false);

    readonly dateFormat = environment.dateFormats.shortDate;
    readonly timeFormat = environment.dateFormats.time;

    agenda: AgendaDTO[] | null | undefined;
    scrollToSection() {
        const element = document.getElementById('agenda');
        if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
        }
    }

    ngOnInit(): void {
        this.getAgenda();
    }

    getAgenda(): void {
        this.agendaService.getAgenda().subscribe({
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

    goToLectures(): void {
        this.navigationService.goToLectures();
    }
}
