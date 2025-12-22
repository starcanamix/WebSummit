import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';
import { News } from '../../models/news.model';
import { Response } from '../../models/response.model';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class NewsService {
    private readonly apiUrl = `${environment.backendUrl}/api/news`;
    private readonly http: HttpClient = inject(HttpClient);

    getNews(): Observable<Response<News[]>> {
        return this.http.get<Response<News[]>>(`${this.apiUrl}`);
    }

}
