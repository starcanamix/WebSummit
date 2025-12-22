import { inject, Injectable } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { LocalStorageService } from '../../shared/services/localStorage/localStorage.service';
import { AgendaDTO } from '../../shared/models/agendaDTO';

@Injectable({
    providedIn: 'root',
})
export class NavigationService {
    private readonly router: Router = inject(Router);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);

    goToHome(): void {
        this.router.navigate(['home']);
    }

    goToLogin(): void {
        this.router.navigate(['login']);
    }

    goToLoginWithReturnUrl(): void {
        this.router.navigate(['login'], { queryParams: { returnUrl: this.router.url } });
    }

    goToForbidden(): void {
        this.router.navigate(['forbidden']);
    }

    goToNotFound(): void {
        this.router.navigate(['not-found']);
    }

    goToResetPassword(): void {
        this.router.navigate(['forgot-password']);
    }

    goToSignup(): void {
        this.router.navigate(['signup']);
    }

    goToErrorPage(): void {
        this.router.navigate(['error']);
    }

    gotToAdminDashboard(): void {
        this.router.navigate(['admin-dashboard']);
    }

    redirectAfterLogin(): void {
        const returnUrl = this.activatedRoute.snapshot.queryParams['returnUrl'] || 'home';
        this.router.navigate([returnUrl]);
    }

    goToProfile(): void {
        this.router.navigate([`user/${this.localStorageService.getUserId()}`]);
    }

    goToChats(chatId?: number): void {
        if(chatId) this.router.navigate([`chats`], { queryParams: { selectedChatId: chatId }});
        else this.router.navigate(['/chats']);
    }

    goToLectures(): void {
        this.router.navigate(['lectures']);
    }

    goToLecture(lectureId: string): void {
        this.router.navigate([`lectures/${lectureId}`])
    }

    isChatRoute(): boolean {
        return this.router.url == '/chats';
    }

}
