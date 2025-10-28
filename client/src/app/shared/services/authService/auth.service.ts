import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { LocalStorageService } from '../../../shared/services/localStorage/localStorage.service';
import { Observable } from 'rxjs';
import { Response } from '../../../shared/models/response.model';
import { environment } from '../../../../environments/environment';
import { RouteConstants } from '../../../shared/constants/routeConstants.constant';
import { LoginRequest } from '../../../features/login/models/loginRequest.model';
import { LoginResponse } from '../../../features/login/models/loginResponse.model';
import { SignupResponse } from '../../../features/signup/models/signupResponse';
import { SignupRequest } from '../../../features/signup/models/SignupRequest';
import { UserDto } from '../../models/userDto.model';

@Injectable({
    providedIn: 'root',
})
export class AuthService {
    private readonly apiUrl = `${environment.backendUrl}/api/auth`;

    private readonly http: HttpClient = inject(HttpClient);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);

    login(loginRequest: LoginRequest): Observable<Response<LoginResponse>> {
        return this.http.post<Response<LoginResponse>>(
            `${this.apiUrl}/${RouteConstants.loginRoute}`,
            loginRequest
        );
    }

    signup(signupRequest: SignupRequest): Observable<Response<SignupResponse>> {
        return this.http.post<Response<SignupResponse>>(
            `${this.apiUrl}/${RouteConstants.signupRoute}`,
            signupRequest
        );
    }

    logout(): void {
        this.localStorageService.logout();
    }

    requestPasswordReset(email: string): Observable<Response<string>> {
        return this.http.post<Response<string>>(`${this.apiUrl}/request-reset`, { email });
    }

    confirmPasswordReset(token: string, password: string) {
        return this.http.post(`${this.apiUrl}/confirm-reset`, { token, password });
    }

    getCurrentUser(): UserDto | null {
        const token = localStorage.getItem('Jwt-token');
        if (!token) return null;

        try {
            const payload = JSON.parse(atob(token.split('.')[1]));

            const user: UserDto = {
                id: payload.id,
                email: payload.email,
                firstName: payload.firstName,
                lastName: payload.lastName,
                role: payload.role,
                profilePicture: null,
            };

            return user;
        } catch (e) {
            return null;
        }
    }

    validateResetToken(token: string): Observable<Response<boolean>> {
        return this.http.get<Response<boolean>>(
            `${this.apiUrl}/validate-reset-token?token=${token}`
        );
    }
}
