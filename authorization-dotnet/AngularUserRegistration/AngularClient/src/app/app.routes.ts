import { Routes } from '@angular/router';

import { Home } from './home/home';
import { NotFound } from './error-pages/not-found/not-found';

export const routes: Routes = [
  { path: 'home', component: Home },
  { path: 'company', loadChildren: () => import('./company/company.routes').then(m => m.routes) },
  { path: 'authentication', loadChildren: () => import('./authentication/authentication.routes').then(m => m.routes) },
  { path: '404', component: NotFound },
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: '**', redirectTo: '/404' }
];
