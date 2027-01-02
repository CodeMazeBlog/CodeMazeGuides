import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';

import { ErrorDialog } from './dialogs/error-dialog/error-dialog';
import { ErrorHandlerService } from './error-handler.service';
import { RepositoryService } from './repository.service';

describe('ErrorHandlerService', () => {
  let service: ErrorHandlerService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(ErrorHandlerService);
  });

  const failWith = (answer: (request: TestRequest) => void) => {
    TestBed.inject(RepositoryService).getData('api/owner').subscribe({
      error: (error: HttpErrorResponse) => service.handleError(error)
    });
    answer(TestBed.inject(HttpTestingController).expectOne(() => true));
  };

  for (const status of [500, 404]) {
    it(`should open the ${status} page for the status code ${status}`, () => {
      const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

      failWith(request => request.flush(null, { status, statusText: 'Error' }));

      expect(navigate).toHaveBeenCalledWith([`/${status}`]);
    });
  }

  it('should keep a text answer of the server as the message', () => {
    failWith(request => request.flush('Cannot delete owner. It has related accounts.', { status: 400, statusText: 'Bad Request' }));

    expect(service.errorMessage).toBe('Cannot delete owner. It has related accounts.');
  });

  it('should take the title of a ProblemDetails answer', () => {
    failWith(request => request.flush(
      { title: 'One or more validation errors occurred.', status: 400, errors: { Name: ['Name is required'] } },
      { status: 400, statusText: 'Bad Request' }));

    expect(service.errorMessage).toBe('One or more validation errors occurred.');
  });

  it('should give a readable message when the server is down', () => {
    failWith(request => request.error(new ProgressEvent('error')));

    expect(service.errorMessage).toBe('The server is not available.');
  });

  it('should show the message in the error dialog without any setting from the caller', () => {
    const open = vi.spyOn(TestBed.inject(MatDialog), 'open');

    failWith(request => request.flush('Name is required', { status: 400, statusText: 'Bad Request' }));

    expect(open).toHaveBeenCalledWith(ErrorDialog, expect.objectContaining({ data: { errorMessage: 'Name is required' } }));
  });
});
