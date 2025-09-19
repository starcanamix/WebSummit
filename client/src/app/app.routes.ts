import { Routes } from '@angular/router';
import { LayoutComponent } from './features/layout/pages/layout.component/layout.component';
import { HomePageComponent } from './features/home/pages/homePage.component/homePage.component';

export const routes: Routes = [
{
  path: '',
  component: LayoutComponent,
  children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { path: 'home', component: HomePageComponent }
  ]
}
];