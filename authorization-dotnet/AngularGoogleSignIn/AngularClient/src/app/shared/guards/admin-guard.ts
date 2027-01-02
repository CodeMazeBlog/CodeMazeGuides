import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthenticationService } from '../services/authentication.service';

export const adminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthenticationService);
  const router = inject(Router);

  if (authService.isUserAdmin()) {
    return true;
  }

  return router.createUrlTree(['/forbidden'], { queryParams: { returnUrl: state.url } });
};
