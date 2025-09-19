import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () => import('./features/layout/pages/layout/layout.component').then(m => m.LayoutComponent),
        children: [
            { path: '', redirectTo: 'home', pathMatch: 'full' },
            { path: 'home', loadComponent: () => import('./features/home/pages/homePage.component/homePage.component').then(m => m.HomePageComponent)},
        ],
    },
    {
        path: 'login',
        loadComponent: () => import('./features/login/pages/login.page/login.page').then(m => m.LoginPage),
    },
];
