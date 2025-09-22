import { Routes } from '@angular/router';
import { unauthorizedGuard } from './core/guards/unauthorized-guard';
import { authorizedGuard } from './core/guards/authorized-guard';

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
];
