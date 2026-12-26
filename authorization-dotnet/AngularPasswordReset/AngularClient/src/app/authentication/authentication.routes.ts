import { Routes } from '@angular/router';

import { ForgotPassword } from './forgot-password/forgot-password';
import { Login } from './login/login';
import { RegisterUser } from './register-user/register-user';
import { ResetPassword } from './reset-password/reset-password';

export const routes: Routes = [
  { path: 'register', component: RegisterUser },
  { path: 'login', component: Login },
  { path: 'forgotpassword', component: ForgotPassword },
  { path: 'resetpassword', component: ResetPassword }
];
