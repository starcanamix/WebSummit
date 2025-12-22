import { LectureDetailsComponent } from './shared/components/lectureDetails/lectureDetails.component';
import { Routes } from '@angular/router';
import { unauthorizedGuard } from './core/guards/unauthorized.guard';
import { roleGuard } from './core/guards/role.guard';
import { authorizedGuard } from './core/guards/authorized.guard';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () =>
            import('./features/layout/pages/layout/layout.component').then(
                (m) => m.LayoutComponent
            ),
        children: [
            { path: '', redirectTo: 'home', pathMatch: 'full' },
            {
                path: 'home',
                loadComponent: () =>
                    import('./features/home/pages/homePage/homePage.component').then(
                        (m) => m.HomePageComponent
                    ),
            },
            {
                path: 'admin-dashboard',
                loadComponent: () =>
                    import(
                        './features/adminDashboard/pages/adminDashboardComponent/adminDashboard.component'
                    ).then((m) => m.AdminDashboardComponent),
                canActivate: [roleGuard(['Admin'])],
            },
            {
                path: 'chats',
                loadComponent: () =>
                    import('./features/chat/pages/chatComponent/chat.component').then(
                        (m) => m.ChatComponent
                    ),
                    canActivate: [authorizedGuard],
            },
            {
                path: 'user/:id',
                loadComponent: () =>
                    import('./features/profile/pages/profilePage/profilePage.component').then(
                        (m) => m.ProfilePageComponent
                    ),
            },
            {
                path: 'lectures',
                loadComponent: () =>
                    import('./features/lectures/pages/lecturesPage/lecturesPage.component').then(
                        (m) => m.LecturesPageComponent
                    ),
            },
            {
                    path: 'lectures/:id',
                    loadComponent: () =>
                        import('./features/lectures/pages/lectureDetails/lectureDetails.component').then(
                        (m) => m.LectureDetailsComponent
                    )
            },
        ],
    },
    {
        path: 'login',
        loadComponent: () =>
            import('./features/login/pages/loginComponent/login.component').then(
                (m) => m.LoginPage
            ),
        canActivate: [unauthorizedGuard],
    },
    {
        path: 'forgot-password',
        loadComponent: () =>
            import(
                './features/passwordReset/forgotPassword/pages/forgotPassword/forgotPassword.component'
            ).then((m) => m.ForgotPasswordComponent),
    },
    {
        path: 'reset-password',
        loadComponent: () =>
            import(
                './features/passwordReset/resetPassword/pages/resetPassword/resetPassword.component'
            ).then((m) => m.ResetPasswordComponent),
    },
    {
        path: 'error',
        loadComponent: () =>
            import('./shared/pages/error/error.component').then((m) => m.ErrorComponent),
    },
    {
        path: 'forbidden',
        loadComponent: () =>
            import('./shared/pages/forbiddenComponent/forbidden.component').then(
                (m) => m.ForbiddenComponent
            ),
    },
    {
        path: 'not-found',
        loadComponent: () =>
            import('./shared/pages/notFound/notFound.component').then(
                (m) => m.NotFoundComponent
            ),
    },
    {
        path: 'signup',
        loadComponent: () =>
            import('./features/signup/pages/signupComponent/signup.component').then(
                (m) => m.SignupComponent
            ),
    },
];
