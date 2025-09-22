import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { LocalStorageService } from '../../../shared/services/localStorage/localStorage.service';
import { LoginRequest } from '../models/loginResponse.model';
import { map, Observable } from 'rxjs';
import { LoginResponse } from '../models/loginRequest.model';
import { Response } from '../../../shared/models/response.model';
import { environment } from '../../../../environments/environment';
import { RouteConstants } from '../../../shared/constants/routeConstants.constant';

@Injectable({
    providedIn: 'root',
})
export class AuthService {
    private readonly apiUrl = `${environment.API_URL}/auth`;

    private readonly http: HttpClient = inject(HttpClient);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);

    login(loginRequest: LoginRequest): Observable<Response<LoginResponse>> {
        return this.http
            .post<Response<LoginResponse>>(
                `${this.apiUrl}/${RouteConstants.loginRoute}`,
                loginRequest
            )
            .pipe(
                map((response) => {
                    if (response && response.success && response.data) {
                        this.localStorageService.setUserCredentials(response.data);
                    }

                    return response;
                })
            );
    }

    logout(): void {
        localStorage.clear();
    }
}
