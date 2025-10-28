import { Response } from './../../models/response.model';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Chat } from '../../models/chat.model';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Message } from '../../models/message.model';



@Injectable({
    providedIn: 'root',
})
export class ChatService {
    http: HttpClient = inject(HttpClient);
    private readonly apiUrl = `${environment.backendUrl}/api/chat`;

    getUserChats(userId: number, name: string, skip: number, take: number): Observable<Response<Chat[]>> {
        let params = new HttpParams().set('userId', userId.toString());
        params = params.set('name', name);
        params = params.set('skip', skip);
        params = params.set('take', take);
        return this.http.get<Response<Chat[]>>(`${this.apiUrl}/chats`, { params });
    }

    getUserChatIds(userId: number): Observable<Response<number[]>> {
        let params = new HttpParams().set('userId', userId.toString());
        return this.http.get<Response<number[]>>(`${this.apiUrl}/chat-ids`, { params });
    }

    getMessages(chatId: number, skip: number, take: number): Observable<Response<Message[]>> {
        let params = new HttpParams().set('skip', skip.toString());
        params = params.set('take', take.toString());
        return this.http.get<Response<Message[]>>(`${this.apiUrl}/${chatId}/messages`, { params });
    }

    getChatById(chatId: number): Observable<Response<Chat>> {
        const params = new HttpParams().set('chatId', chatId.toString());
        return this.http.get<Response<Chat>>(`${this.apiUrl}`, {params});
    }

    createChat(chatName: string | null, adminId: number | null, userIds: number[]): Observable<Response<Chat>> {
        return this.http.post<Response<Chat>>(`${this.apiUrl}/create`, {chatName, adminId, userIds});
    }

    deleteChat(chatId: number): Observable<Response<string>> {
        const params = new HttpParams().set('chatId', chatId.toString());
        return this.http.delete<Response<string>>(`${this.apiUrl}/delete`);
    }

    resetUnreadMessages(chatId: number, userId: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/reset-unread`, {chatId, userId});
    }

    setUnreadMessages(chatId: number, userId: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/new-unread`, {chatId, userId});
    }

    removeParticipantFromChat(chatId: number, userId: number): Observable<Response<string>> {
        let params = new HttpParams().set('chatId', chatId.toString());
        params = params.set('userId', userId.toString());
        return this.http.delete<Response<string>>(`${this.apiUrl}/leave`, {params});
    }

    addParticipantToChat(chatId: number, userId: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/join`, {chatId, userId});
    }

    renameChat(chatId: number, chatName: string): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/rename`, {chatId, chatName});
    }

    copyChatMessages(chat1Id: number, chat2Id: number): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/copy`, {chat1Id, chat2Id});
    }

    createCompanyChat(creatorId: number, company: string): Observable<Response<Chat>> {
        return this.http.post<Response<Chat>>(`${this.apiUrl}/create-company`, {creatorId, company});
    }

}
