import { Routes } from '@angular/router';

import { EmailConfirmation } from './email-confirmation/email-confirmation';
import { ForgotPassword } from './forgot-password/forgot-password';
import { Login } from './login/login';
import { RegisterUser } from './register-user/register-user';
import { ResetPassword } from './reset-password/reset-password';
import { TwoStepVerification } from './two-step-verification/two-step-verification';

export const routes: Routes = [
  { path: 'register', component: RegisterUser },
  { path: 'login', component: Login },
  { path: 'forgotpassword', component: ForgotPassword },
  { path: 'resetpassword', component: ResetPassword },
  { path: 'emailconfirmation', component: EmailConfirmation },
  { path: 'twostepverification', component: TwoStepVerification }
];
