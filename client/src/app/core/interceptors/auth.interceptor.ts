import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { LocalStorageService } from './../../shared/services/localStorage/localStorage.service';
import { catchError, throwError } from 'rxjs';
import { NavigationService } from '../services/navigation.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const localStorageService: LocalStorageService = inject(LocalStorageService);
    const navigationService: NavigationService = inject(NavigationService);
    const token = localStorageService.getToken();

    const authReq = token
        ? req.clone({
              setHeaders: {
                  Authorization: `Bearer ${token}`,
              },
          })
        : req;

    return next(authReq).pipe(
        catchError((error) => {
            if (error.status === 401) {
                localStorageService.logout();
                navigationService.goToLoginWithReturnUrl();
            } else if (error.status === 403) {
                navigationService.goToForbidden();
            } else if (error.status === 500) {
                navigationService.goToErrorPage();
            }

            return throwError(() => error);
        })
    );
};
