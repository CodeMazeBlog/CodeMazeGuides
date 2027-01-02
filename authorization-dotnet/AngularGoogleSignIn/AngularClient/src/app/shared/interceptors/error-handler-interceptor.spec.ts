import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';

import { errorHandlerInterceptor } from './error-handler-interceptor';

describe('errorHandlerInterceptor', () => {
  const url = 'https://localhost:5001/api/accounts/registration';
  const router = { url: '/authentication/register', navigate: vi.fn() };

  beforeEach(() => {
    router.url = '/authentication/register';
    router.navigate.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([errorHandlerInterceptor])),
        provideHttpClientTesting(),
        { provide: Router, useValue: router }
      ]
    });
  });

  const messageOf = (body: any, status: number, statusText: string) => {
    let message: string | undefined;
    TestBed.inject(HttpClient).get(url).subscribe({ error: (err: Error) => message = err.message });
    TestBed.inject(HttpTestingController).expectOne(url).flush(body, { status, statusText });
    return message;
  };

  it('puts each Identity error on its own line', () => {
    const errors = ['Passwords must be at least 6 characters.', "Passwords must have at least one digit ('0'-'9')."];
    expect(messageOf({ isSuccessfulRegistration: false, errors }, 400, 'Bad Request')).toBe(errors.join('\n'));
  });

  it('reads the validation errors of the API, on any page', () => {
    router.url = '/authentication/login';
    const errors = { Email: ['Email is required.'], Password: ['Password is required'] };
    expect(messageOf({ title: 'One or more validation errors occurred.', errors }, 400, 'Bad Request'))
      .toBe('Email is required.\nPassword is required');
  });

  it('shows a plain text answer as it is, also on the Registration page', () => {
    expect(messageOf('Invalid Request', 400, 'Bad Request')).toBe('Invalid Request');
  });

  it('goes to the 404 page for a missing address', () => {
    messageOf(null, 404, 'Not Found');
    expect(router.navigate).toHaveBeenCalledWith(['/404']);
  });

  it('shows the message of the API on the authentication pages, also when the address holds a returnUrl', () => {
    for (const page of ['/authentication/login', '/authentication/login?returnUrl=%2Fcompany%2Fcompanies', '/authentication/twostepverification?provider=Email']) {
      router.url = page;
      expect(messageOf({ errorMessage: 'Email is not confirmed' }, 401, 'Unauthorized')).toBe('Email is not confirmed');
    }
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('goes to the Login page when another page gets a 401', () => {
    router.url = '/company/companies';
    messageOf(null, 401, 'Unauthorized');
    expect(router.navigate).toHaveBeenCalledWith(['/authentication/login'], { queryParams: { returnUrl: '/company/companies' } });
  });

  it('goes to the Forbidden page for a 403', () => {
    router.url = '/privacy';
    expect(messageOf(null, 403, 'Forbidden')).toBe('Forbidden');
    expect(router.navigate).toHaveBeenCalledWith(['/forbidden'], { queryParams: { returnUrl: '/privacy' } });
  });

  it('has a message when the API does not answer', () => {
    let message: string | undefined;
    TestBed.inject(HttpClient).get(url).subscribe({ error: (err: Error) => message = err.message });
    TestBed.inject(HttpTestingController).expectOne(url).error(new ProgressEvent('error'));
    expect(message).toContain(`Http failure response for ${url}: 0`);
  });
});
