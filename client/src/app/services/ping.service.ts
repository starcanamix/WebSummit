import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environment';

@Injectable({
    providedIn: 'root'
})
export class PingService {
    private readonly apiUrl = `${environment.API_URL}/Ping`;

    constructor(private readonly http: HttpClient) {}

    ping(): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/ping`);
    }
}
