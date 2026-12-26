import { HttpErrorResponse } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';

import { ErrorDialog } from './dialogs/error-dialog/error-dialog';

@Service()
export class ErrorHandlerService {
  public errorMessage: string = '';

  private router = inject(Router);
  private dialog = inject(MatDialog);

  public handleError = (error: HttpErrorResponse) => {
    if (error.status === 500) {
      this.handle500Error(error);
    }
    else if (error.status === 404) {
      this.handle404Error(error);
    }
    else {
      this.handleOtherError(error);
    }
  }

  private handle500Error = (error: HttpErrorResponse) => {
    this.createErrorMessage(error);
    this.router.navigate(['/500']);
  }

  private handle404Error = (error: HttpErrorResponse) => {
    this.createErrorMessage(error);
    this.router.navigate(['/404']);
  }

  private handleOtherError = (error: HttpErrorResponse) => {
    this.createErrorMessage(error);
    this.dialog.open(ErrorDialog, {
      width: '400px',
      disableClose: true,
      data: { errorMessage: this.errorMessage }
    });
  }

  private createErrorMessage = (error: HttpErrorResponse) => {
    if (error.status === 0) {
      this.errorMessage = 'The server is not available.';
    }
    else if (typeof error.error === 'string') {
      this.errorMessage = error.error;
    }
    else {
      this.errorMessage = error.error?.title ?? error.message;
    }
  }
}
