import { inject, Injectable, OnDestroy, OnInit } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { LocalStorageService } from '../localStorage/localStorage.service';
import { TranslateService } from '../../../core/internationalization/translate.service';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';
import { Response } from '../../models/response.model';
import { NotificationDTO } from '../../models/notificationDTO';
import { HttpClient } from '@angular/common/http';
import { AddNotificationDTO } from '../../models/addNotificationDTO';

@Injectable({
    providedIn: 'root',
})
export class NotificationService implements OnInit, OnDestroy {
    private readonly apiUrl = `${environment.API_URL}/notification`;
    private readonly http: HttpClient = inject(HttpClient);
    private hubConnection!: signalR.HubConnection;
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly translateService: TranslateService = inject(TranslateService);

    ngOnInit(): void {
        if (this.localStorageService.isLoggedIn()) this.startConnection();
    }

    private startConnection(): void {
        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(`${environment.BACK_URL}/notificationHub`, {
                accessTokenFactory: () => this.localStorageService.getToken() || '',
            })
            .withAutomaticReconnect()
            .build();

        this.hubConnection
            .start()
            .then(() => {
                this.hubConnection.on('LectureNotification', this.handleLectureNotification);
            })
            .catch((err) => console.error(err));
    }

    private showLectureNotification(title: string): void {
        const msg: string =
            this.translateService.translate('lecture') +
            ' ' +
            title +
            ' ' +
            this.translateService.translate('startsIn');

        if (Notification.permission === 'granted') {
            new Notification(this.translateService.translate('notification'), {
                body: msg,
            });
        } else if (Notification.permission !== 'denied') {
            Notification.requestPermission().then((permission) => {
                if (permission === 'granted') {
                    new Notification(this.translateService.translate('notification'), {
                        body: msg,
                    });
                }
            });
        }
    }

    private handleLectureNotification = (title: string): void => {
        this.showLectureNotification(title);
    };

    getUserNotifications(
        id: number,
        skip: number,
        take: number
    ): Observable<Response<NotificationDTO[]>> {
        return this.http.get<Response<NotificationDTO[]>>(
            `${this.apiUrl}/${id}?skip=${skip}&take=${take}`
        );
    }

    markAsRead(id: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/${id}/read`, null);
    }

    markAsUnread(id: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/${id}/unread`, null);
    }

    markAllAsRead(userId: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/${userId}/all-read`, null);
    }

    addNotification(notification: AddNotificationDTO): Observable<Response<NotificationDTO>> {
        return this.http.post<Response<NotificationDTO>>(`${this.apiUrl}`, notification);
    }

    ngOnDestroy(): void {
        this.hubConnection.off('LectureNotification', this.handleLectureNotification);
    }
}
