import { Response } from './../../models/response.model';
import { UpdateApprovalModel } from './../../models/updateApproval.model';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { User } from '../../models/user.model';
import { UserQueryParams } from '../../../features/adminDashboard/models/userQueryParams';
import { PaginationResult } from '../../models/paginationResultModel';
import { UserProfileDTO } from '../../models/UserProfileDTO';
import { signal, WritableSignal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { catchError, map, throwError } from 'rxjs';
import { ChangePasswordDTO } from '../../models/changePasswordDTO';
import { TranslateService } from '../../../core/internationalization/translate.service';

@Injectable({
    providedIn: 'root',
})
export class UserService {
    private readonly apiUrl = `${environment.BACK_URL}/api/user`;
    private readonly http: HttpClient = inject(HttpClient);
    private readonly translateService: TranslateService = inject(TranslateService);

    getUsers(params: UserQueryParams): Observable<PaginationResult<User>> {
        let httpParams = new HttpParams();

        if (params.username) {
            httpParams = httpParams.set('username', params.username);
        }

        if (params.firstName) {
            httpParams = httpParams.set('firstName', params.firstName);
        }

        if (params.lastName) {
            httpParams = httpParams.set('lastName', params.lastName);
        }

        if (params.email) {
            httpParams = httpParams.set('email', params.email);
        }

        if (params.company) {
            httpParams = httpParams.set('company', params.company);
        }

        if (params.role) {
            httpParams = httpParams.set('role', params.role);
        }

        if (params.sortBy) {
            httpParams = httpParams.set('sortBy', params.sortBy);
        }

        if (params.ascending != null) {
            httpParams = httpParams.set('ascending', params.ascending);
        }

        if (params.pageIndex) {
            httpParams = httpParams.set('pageIndex', params.pageIndex);
        }

        if (params.pageSize) {
            httpParams = httpParams.set('pageSize', params.pageSize);
        }

        return this.http.get<PaginationResult<User>>(`${this.apiUrl}/get-users`, {
            params: httpParams,
        });
    }

    getUsersByCompanyName(params: UserQueryParams, company: string): Observable<Response<User[]>> {
        let httpParams = new HttpParams();

        if (params.username) {
            httpParams = httpParams.set('username', params.username);
        }

        httpParams = httpParams.set("company", company);

        return this.http.get<Response<User[]>>(`${this.apiUrl}/company-users`, {params: httpParams});
    }

    updateApproval(userId: number, updateApprovalModel: UpdateApprovalModel): Observable<void> {
        return this.http.put<void>(`${this.apiUrl}/${userId}/approval`, updateApprovalModel);
    }

    private imageSrcSignal: WritableSignal<string | null> = signal(null);

    getUserById(id: number): Observable<Response<User>> {
        return this.http.get<Response<User>>(`${this.apiUrl}/get/${id}`);
    }

    getUser(id: number): Observable<UserProfileDTO> {
        return this.http.get<Response<UserProfileDTO>>(`${this.apiUrl}/${id}`).pipe(
            map((response: Response<UserProfileDTO>) => {
                const data = response.data;

                if (!data) {
                    throw new Error(this.translateService.translate('userNotFound'));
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
                    data.mimeType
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

    updateImageSrc(newSrc: string): void {
        this.imageSrcSignal.set(newSrc);
    }

    clearImageSrc(): void {
        this.imageSrcSignal.set(null);
    }

    changePassword(data: ChangePasswordDTO): Observable<Response<string>> {
        return this.http.put<Response<string>>(`${this.apiUrl}/change-password`, data);
    }

    getCompanies(company: string): Observable<Response<string[]>> {
        const params = new HttpParams().set('company', company);
        return this.http.get<Response<string[]>>(`${this.apiUrl}/companies`, { params });
    }
}
