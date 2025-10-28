import { BaseHubService } from '../baseHubService/basHub.service';
import { Injectable } from '@angular/core';
import { Message } from '../../models/message.model';
import { environment } from '../../../../environments/environment';
import * as signalR from "@microsoft/signalr";


@Injectable({
    providedIn: 'root',
})
export class ChatHubService extends BaseHubService {

    public getConnectionState(): signalR.HubConnectionState | undefined {
        return this.hubConnection?.state;
    }

    constructor() {
        super(environment.signlarRHubs.chatHub);
    }

    joinChat(chatId: number, userId: number): void {
        this.hubConnection.invoke('JoinChat', chatId, userId)
            .catch(err => console.error('Error joining chat:', err));
    }

    leaveChat(chatId: number, userId: number) {
        this.hubConnection.invoke("LeaveChat", chatId, userId);
    }

    userAdded(chatId: number, userId: number) {
        this.hubConnection.invoke("AddUser", chatId, userId);
    }

    onUserAdded(callback: (chatId: number, userId: number) => void) {
        this.hubConnection.on('UserAdded', callback);
    }

    offUserAdded(callback: (chatId: number, userId: number) => void) {
        this.hubConnection.off('UserAdded', callback);
    }

    userRemoved(chatId: number, userId: number) {
        this.hubConnection.invoke("RemoveUser", chatId, userId);
    }

    onUserRemoved(callback: (chatId: number, userId: number) => void) {
        this.hubConnection.on('UserRemoved', callback);
    }

    offUserRemoved(callback: (chatId: number, userId: number) => void) {
        this.hubConnection.off('UserRemoved', callback);
    }

    chatRenamed(chatId: number, chatName: string) {
        console.log(chatId, chatName);

        this.hubConnection.invoke("RenameChat", chatId, chatName);
    }

    onChatRenamed(callback: (chatId: number, chatName: string) => void) {
        this.hubConnection.on("ChatRenamed", callback);
    }

    offChatRenamed(callback: (chatId: number, chatName: string) => void) {
        this.hubConnection.off("ChatRenamed", callback);
    }

    sendMessage(chatId: number, userId: number, content: string): void {
        this.hubConnection.invoke("SendMessage", chatId, userId, content)
            .catch(err => console.error('SendMessage error:', err));
    }

    onMessageReceived(callback: (message: Message) => void) {
        this.hubConnection.on('MessageReceived', callback);
    }

    offMessageReceived(callback: (message: Message) => void) {
        this.hubConnection.off('MessageReceived', callback);
    }

    sendTyping(chatId: number, userId: number): void {
        this.hubConnection.invoke('Typing', chatId, userId);
    }

    onUserTyping(callback: (userId: number, chatId: number) => void) {
        this.hubConnection.on('UserTyping', callback);
    }

    offUserTyping(callback: (userId: number, chatId: number) => void) {
        this.hubConnection.off('UserTyping', callback);
    }

    chatCreated(chatId: number, creatorId: number): void {
        this.hubConnection.invoke('CreateChat', chatId, creatorId);
    }

    onChatCreated(callback: (chatId: number, creatorId: number) => void) {
        this.hubConnection.on("ChatCreated", callback);
    }

    offChatCreated(callback: (chatId: number, creatorId: number) => void) {
        this.hubConnection.off("ChatCreated", callback);
    }

    addUsersToGroup(chatId: number, userIds: number[]) {
        this.hubConnection.invoke("AddUsersToGroup", chatId, userIds);
    }
}
