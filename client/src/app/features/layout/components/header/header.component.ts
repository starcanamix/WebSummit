import { Component, DestroyRef, inject, OnInit, Signal, signal } from '@angular/core';
import { NavigationService } from '../../../../core/services/navigation.service';
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { UserService } from '../../../../shared/services/userService/user.service';
import { UserProfile } from '../../../../shared/models/userProfile.model';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { AuthService } from '../../../../shared/services/authService/auth.service';
import { TranslateMenuComponent } from '../../../../shared/components/translateMenu/translateMenu.component';
import { ActivatedRoute } from '@angular/router';

@Component({
    selector: 'app-header',
    imports: [SharedImportsModule, TranslateMenuComponent],
    templateUrl: './header.component.html',
    styleUrl: './header.component.scss',
})
export class HeaderComponent implements OnInit {
    private readonly navigationService: NavigationService = inject(NavigationService);
    private readonly localStorageService: LocalStorageService = inject(LocalStorageService);
    private readonly userService: UserService = inject(UserService);
    private readonly authService: AuthService = inject(AuthService);
    private destroyRef = inject(DestroyRef);
    private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);

    imageSrc = this.userService.imageSrc;
    isLoggedIn: Signal<boolean> = signal(this.localStorageService.isLoggedIn()).asReadonly();

    currentRoute: string = '';

    logout(): void {
        this.localStorageService.logout();
        this.navigationService.goToLogin();
        this.userService.clearImageSrc();
    }

    goToHome(): void {
        this.navigationService.goToHome();
    }

    goToLogin(): void {
        this.navigationService.goToLogin();
    }

    goToProfile(): void {
        this.navigationService.goToProfile();
    }

    user!: UserProfile;

    ngOnInit(): void {
        this.userService.getUser(this.localStorageService.getUserId()).subscribe({
            next: (user: UserProfile) => {
                this.user = user;

                if (user.profilePictureFile) {
                    let image = `data:${user.mimeType};base64,${user.profilePictureFile}`;
                    this.userService.updateImageSrc(image);
                }
            },
            error: (err) => {},
        });
    }

    isActive(path: string): boolean {
        const currentUrl = (this.activatedRoute.snapshot as any)._routerState.url;
        return currentUrl.includes(path);
    }

    menuVisible = false;

    toggleMenu(): void {
        this.menuVisible = !this.menuVisible;
    }

    goToAdminDashboard(): void {
        this.navigationService.gotToAdminDashboard();
    }

    goToChats(): void {
        this.navigationService.goToChats();
    }

    getRole(): string | null | undefined {
        return this.authService.getCurrentUser()?.role;
    }

    goToLectures(): void {
        this.navigationService.goToLectures();
    }
}
