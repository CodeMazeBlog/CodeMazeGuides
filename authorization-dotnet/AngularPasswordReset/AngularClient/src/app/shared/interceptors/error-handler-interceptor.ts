import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

export const errorHandlerInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);

  const handleError = (error: HttpErrorResponse): string => {
    if (error.status === 404) {
      return handleNotFound(error);
    }
    else if (error.status === 400) {
      return handleBadRequest(error);
    }
    else if (error.status === 401) {
      return handleUnauthorized(error);
    }
    else if (error.status === 403) {
      return handleForbidden(error);
    }

    return error.message;
  };

  const handleNotFound = (error: HttpErrorResponse): string => {
    router.navigate(['/404']);
    return error.message;
  };

  const handleBadRequest = (error: HttpErrorResponse): string => {
    if (error.error?.errors) {
      return Object.values(error.error.errors).flat().join('\n');
    }

    return error.error ? error.error : error.message;
  };

  const handleUnauthorized = (error: HttpErrorResponse): string => {
    if (router.url.startsWith('/authentication/login')) {
      return 'Authentication failed. Wrong Username or Password';
    }
    else {
      router.navigate(['/authentication/login'], { queryParams: { returnUrl: router.url } });
      return error.message;
    }
  };

  const handleForbidden = (error: HttpErrorResponse): string => {
    router.navigate(['/forbidden'], { queryParams: { returnUrl: router.url } });
    return 'Forbidden';
  };

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const errorMessage = handleError(error);
      return throwError(() => new Error(errorMessage));
    })
  );
};
