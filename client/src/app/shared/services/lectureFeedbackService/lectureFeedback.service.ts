import { inject, Injectable } from '@angular/core';
import { LectureFeedback } from '../../models/lectureFeedback.model';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';
import { Response } from '../../models/response.model';
import { HttpClient, HttpParams } from '@angular/common/http';
import { SaveLectureFeedbackRequest } from '../../models/saveLectureFeedbackRequest.model';
import { PaginationResult } from '../../models/paginationResultModel';

@Injectable({
  providedIn: 'root'
})
export class LectureFeedbackService {
    private readonly http: HttpClient = inject(HttpClient);

    private readonly apiUrl = `${environment.BACK_URL}/api/lecture-feedback`;

    getLectureFeedbacksByLectureId(lectureId: string, pageIndex: number, pageSize: number): Observable<Response<PaginationResult<LectureFeedback>>> {
        let params = new HttpParams().set("pageIndex", pageIndex);
        params = params.set("pageSize", pageSize);

        return this.http.get<Response<PaginationResult<LectureFeedback>>>(`${this.apiUrl}/agenda/${lectureId}`, {params});
    }

    saveLectureFeedback(request: SaveLectureFeedbackRequest): Observable<Response<LectureFeedback>> {
        return this.http.post<Response<LectureFeedback>>(`${this.apiUrl}`, {...request});
    }

    deleteLectureFeedback(feedbackId: string): Observable<Response<string>> {
        return this.http.delete<Response<string>>(`${this.apiUrl}/${feedbackId}`);
    }

    updateLectureFeedback(request: SaveLectureFeedbackRequest, feedbackId: string): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/${feedbackId}`, request);
    }
}
