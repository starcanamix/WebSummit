import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../models/response.model';
import { AgendaDTO } from '../../models/agendaDTO';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';

@Injectable({
    providedIn: 'root',
})
export class AgendaService {
    private readonly apiUrl = `${environment.API_URL}/agenda`;
    private readonly http: HttpClient = inject(HttpClient);
    
    getAgenda(lang: string): Observable<Response<AgendaDTO[]>> {
        return this.http.get<Response<AgendaDTO[]>>(`${this.apiUrl}/agendas/${lang}`);
    }
}
