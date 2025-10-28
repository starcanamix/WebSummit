import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Message } from '../../models/message.model';
import { UrlConstants } from '../../constants/url.constants';
import { RouteConstants } from '../../constants/route.constants';
import { HttpClient } from '@angular/common/http';
import { Response } from '../../models/response.model';

@Injectable({
    providedIn: 'root',
})
export class MessageService {
    http: HttpClient = inject(HttpClient);

    getMessages(chatId: number): Observable<Response<Message[]>> {
        return this.http.get<Response<Message[]>>(`${UrlConstants.backendUrl}/api/${RouteConstants.messageRoute}/${chatId}`);
    }
}
