import { Routes } from '@angular/router';

import { Login } from './login/login';
import { RegisterUser } from './register-user/register-user';

export const routes: Routes = [
  { path: 'register', component: RegisterUser },
  { path: 'login', component: Login }
];
