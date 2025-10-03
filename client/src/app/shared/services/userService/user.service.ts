import { UserProfileDTO } from '../../models/UserProfileDTO';
import { UserProfile } from './../../models/userProfile.model';
import { inject, Injectable, signal, WritableSignal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, map, Observable, throwError } from 'rxjs';
import { Response } from '../../models/response.model';
import { ChangePasswordDTO } from '../../models/changePasswordDTO';

@Injectable({
    providedIn: 'root',
})
export class UserService {
    private readonly apiUrl = `${environment.API_URL}/user`;
    private readonly http: HttpClient = inject(HttpClient);
    private imageSrcSignal: WritableSignal<string | null> = signal(null);

    getUser(id: number): Observable<UserProfileDTO> {
        return this.http.get<Response<UserProfileDTO>>(`${this.apiUrl}/${id}`).pipe(
            map((response: Response<UserProfileDTO>) => {
                const data = response.data;

                if (!data) {
                    throw new Error('No user data found in response.');
                }

                return new UserProfileDTO(
                    data.id,
                    data.firstName,
                    data.lastName,
                    data.email,
                    data.jobTitle,
                    data.company,
                    data.department,
                    data.officeLocation,
                    data.position,
                    data.profilePicture,
                    data.profilePictureFile ?? null,
                    data.mimeType,
                );
            }),
            catchError((error: HttpErrorResponse) => {
                return throwError(() => error);
            })
        );
    }

    updateUser(user: UserProfileDTO): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/update`, user);
    }

    uploadPicture(formData: FormData): Observable<Response<string>> {
        return this.http.post<Response<string>>(`${this.apiUrl}/upload-profile-picture`, formData);
    }

    get imageSrc() {
        return this.imageSrcSignal.asReadonly();
    }

    updateImageSrc(newSrc: string) {
        this.imageSrcSignal.set(newSrc);
    }

    clearImageSrc() {
        this.imageSrcSignal.set(null);
    }

    changePassword(data: ChangePasswordDTO): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/change-password`, data);
    }
}
