import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { LocalStorageService } from '../../../shared/services/localStorage/localStorage.service';
import { Observable } from 'rxjs';
import { Response } from '../../../shared/models/response.model';
import { environment } from '../../../../environments/environment';
import { RouteConstants } from '../../../shared/constants/routeConstants.constant';
import { LoginRequest } from '../models/loginRequest.model';
import { LoginResponse } from '../models/loginResponse.model';

@Injectable({
    providedIn: 'root',
})
export class AuthService {
    private readonly apiUrl = `${environment.API_URL}/auth`;

    private readonly http: HttpClient = inject(HttpClient);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);

    login(loginRequest: LoginRequest): Observable<Response<LoginResponse>> {
        return this.http.post<Response<LoginResponse>>(
            `${this.apiUrl}/${RouteConstants.loginRoute}`,
            loginRequest
        );
    }

    logout(): void {
        this.localStorageService.logout();
    }
}
