import { Routes } from '@angular/router';
import { unauthorizedGuard } from './core/guards/unauthorized.guard';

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
                path: 'user/:id',
                loadComponent: () =>
                    import('./features/profile/pages/profilePage/profilePage.component').then(
                        (m) => m.ProfilePageComponent
                    ),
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
        path: 'error',
        loadComponent: () =>
            import('./shared/pages/error/error.component').then(
                (m) => m.ErrorComponent
            ),
    },
    {
        path: 'forbidden',
        loadComponent: () =>
            import('./shared/pages/forbidden/forbidden.component').then(
                (m) => m.ForbiddenComponent
            ),
    },
];
