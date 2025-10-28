import * as signalR from "@microsoft/signalr";
import { LocalStorageConstants } from '../../constants/localStorage.constants';
import { environment } from '../../../../environments/environment';

export class BaseHubService {
    protected hubConnection!: signalR.HubConnection;
    private connectionPromise!: Promise<void>

    constructor(hubUrl: string) {
        this.connectionPromise = this.startConnection(hubUrl);
    }

    private async startConnection(hubUrl: string): Promise<void> {
        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(`${environment.backendUrl}/${hubUrl}`, {
                accessTokenFactory: () => {
                    return localStorage.getItem(LocalStorageConstants.jwt) || '';
                },
            })
            .withAutomaticReconnect()
            .configureLogging(environment.production ? signalR.LogLevel.Error : signalR.LogLevel.Trace)
            .build();

        return this.hubConnection.start().catch((err) => console.error('SignalR connection error: ', err));
    }


  public waitForConnection(): Promise<void> {
    return this.connectionPromise;
  }

}
