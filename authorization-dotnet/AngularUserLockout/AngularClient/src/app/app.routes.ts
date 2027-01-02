import { Routes } from '@angular/router';

import { Home } from './home/home';
import { NotFound } from './error-pages/not-found/not-found';
import { Forbidden } from './forbidden/forbidden';
import { Privacy } from './privacy/privacy';
import { adminGuard } from './shared/guards/admin-guard';
import { authGuard } from './shared/guards/auth-guard';

export const routes: Routes = [
  { path: 'home', component: Home },
  { path: 'company', loadChildren: () => import('./company/company.routes').then(m => m.routes), canActivate: [authGuard] },
  { path: 'authentication', loadChildren: () => import('./authentication/authentication.routes').then(m => m.routes) },
  { path: 'privacy', component: Privacy, canActivate: [authGuard, adminGuard] },
  { path: 'forbidden', component: Forbidden },
  { path: '404', component: NotFound },
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: '**', redirectTo: '/404' }
];
