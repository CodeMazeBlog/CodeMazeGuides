import { Routes } from '@angular/router';

import { NotFound } from './error-pages/not-found/not-found';
import { ServerError } from './error-pages/server-error/server-error';
import { Home } from './home/home';

export const routes: Routes = [
  { path: 'home', component: Home },
  { path: 'owner', loadChildren: () => import('./owner/owner.routes').then(m => m.routes) },
  { path: '404', component: NotFound },
  { path: '500', component: ServerError },
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: '**', redirectTo: '/404' }
];
