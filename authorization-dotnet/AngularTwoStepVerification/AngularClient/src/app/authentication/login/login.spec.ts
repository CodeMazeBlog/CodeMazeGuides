import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { appConfig } from '../../app.config';
import { AuthenticationService } from '../../shared/services/authentication.service';
import { Login } from './login';

describe('Login', () => {
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
  });

  const logIn = () => {
    const login = harness.routeDebugElement!.componentInstance as Login;
    login.loginUser({ username: 'anna@example.com', password: 'Anna_Pass' });

    return TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith('/api/accounts/login'));
  };

  it('stores the token, tells the menu and goes to the Home page', async () => {
    const states: boolean[] = [];
    TestBed.inject(AuthenticationService).authChanged.subscribe(state => states.push(state));
    await harness.navigateByUrl('/authentication/login');

    const request = logIn();
    expect(request.request.body).toEqual({ email: 'anna@example.com', password: 'Anna_Pass' });
    request.flush({ isAuthSuccessful: true, errorMessage: null, token: 'the token' });
    await harness.fixture.whenStable();

    expect(localStorage.getItem('token')).toBe('the token');
    expect(states).toEqual([true]);
    expect(TestBed.inject(Router).url).toBe('/home');
  });

  it('goes back to the page from the returnUrl, with its own query string', async () => {
    await harness.navigateByUrl('/authentication/login?returnUrl=%2Fhome%3Fpage%3D2');

    logIn().flush({ isAuthSuccessful: true, errorMessage: null, token: 'the token' });
    await harness.fixture.whenStable();

    expect(TestBed.inject(Router).url).toBe('/home?page=2');
  });

  it('shows the error message for wrong credentials', async () => {
    await harness.navigateByUrl('/authentication/login');

    logIn().flush({ errorMessage: 'Invalid Authentication' }, { status: 401, statusText: 'Unauthorized' });
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.querySelector('[role=alert]')?.textContent)
      .toBe('Invalid Authentication');
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('shows that the account is locked out, also after a redirect from the Companies page', async () => {
    await harness.navigateByUrl('/company/companies');
    expect(TestBed.inject(Router).url).toBe('/authentication/login?returnUrl=%2Fcompany%2Fcompanies');

    logIn().flush({ errorMessage: 'The account is locked out' }, { status: 401, statusText: 'Unauthorized' });
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.querySelector('[role=alert]')?.textContent).toBe('The account is locked out');
  });
});
