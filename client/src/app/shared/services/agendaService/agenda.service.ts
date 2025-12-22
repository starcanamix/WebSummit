import { Response } from './../../models/response.model';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AgendaDTO } from '../../models/agendaDTO';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { AgendaUpdateParticipantDTO } from '../../models/agendaUpdateParticipantDTO';
import { AgendaDaysAndPresentersDTO } from '../../models/agendaDaysAndPresentersDTO';

@Injectable({
    providedIn: 'root',
})
export class AgendaService {
    private readonly apiUrl = `${environment.API_URL}/agenda`;
    private readonly http: HttpClient = inject(HttpClient);

    getAgenda(): Observable<Response<AgendaDTO[]>> {
        return this.http.get<Response<AgendaDTO[]>>(`${this.apiUrl}`);
    }

    getAgendaSorted(
        search: string,
        sort: string,
        sortMode: string,
        presenter: string,
        date: string,
        pageIndex: number,
        pageSize: number,
    ): Observable<Response<AgendaDTO[]>> {
        return this.http.get<Response<AgendaDTO[]>>(
            `${this.apiUrl}/sorted?search=${search}&presenter=${presenter}&sortColumn=${sort}&sortMode=${sortMode}&date=${date}&pageIndex=${pageIndex}&pageSize=${pageSize}`
        );
    }

    getDaysAndPresenters(): Observable<Response<AgendaDaysAndPresentersDTO[]>> {
        return this.http.get<Response<AgendaDaysAndPresentersDTO[]>>(
            `${this.apiUrl}/days-and-presenters`
        );
    }

    registerParticipant(
        data: AgendaUpdateParticipantDTO,
        agendaId: string
    ): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/${agendaId}/participants`, data);
    }

    removeParticipant(agendaId: string, userId: number): Observable<Response<string>> {
        return this.http.delete<Response<string>>(
            `${this.apiUrl}/${agendaId}/participants/${userId}`
        );
    }

    getLectureById(lectureId: string): Observable<Response<AgendaDTO>> {
        return this.http.get<Response<AgendaDTO>>(`${this.apiUrl}/${lectureId}`)
    }
}
