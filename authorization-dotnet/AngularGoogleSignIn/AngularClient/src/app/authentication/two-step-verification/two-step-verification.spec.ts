import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { appConfig } from '../../app.config';
import { Login } from '../login/login';
import { TwoStepVerification } from './two-step-verification';

describe('TwoStepVerification', () => {
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
  });

  const url = () => TestBed.inject(Router).url;
  const request = (path: string) => TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith(path));

  const logInWithThePassword = async () => {
    await harness.navigateByUrl('/authentication/login?returnUrl=%2Fhome%3Fpage%3D2');
    const login = harness.routeDebugElement!.componentInstance as Login;
    login.loginUser({ username: 'anna@example.com', password: 'Anna_Pass' });
    request('/api/accounts/login').flush({ is2StepVerificationRequired: true, provider: 'Email', loginToken: 'the login token', token: null });
    await harness.fixture.whenStable();
  };

  const enterTheCode = () => {
    const page = harness.routeDebugElement!.componentInstance as TwoStepVerification;
    page.loginUser({ twoFactorCode: '123456' });

    return request('/api/accounts/twostepverification');
  };

  it('opens after the password, stores no token and keeps the login token out of the address', async () => {
    await logInWithThePassword();

    expect(url()).toBe('/authentication/twostepverification?returnUrl=%2Fhome%3Fpage%3D2&provider=Email&email=anna@example.com');
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('sends the code with the login token and finishes the login', async () => {
    await logInWithThePassword();

    const verification = enterTheCode();
    expect(verification.request.body)
      .toEqual({ email: 'anna@example.com', provider: 'Email', token: '123456', loginToken: 'the login token' });
    verification.flush({ isAuthSuccessful: true, token: 'the token' });
    await harness.fixture.whenStable();

    expect(localStorage.getItem('token')).toBe('the token');
    expect(url()).toBe('/home?page=2');
  });

  it('shows the message for a wrong code', async () => {
    await logInWithThePassword();

    enterTheCode().flush('Invalid Token Verification', { status: 400, statusText: 'Bad Request' });
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.querySelector('[role=alert]')?.textContent).toBe('Invalid Token Verification');
  });

  it('stays on the page when the account gets locked out', async () => {
    await logInWithThePassword();

    enterTheCode().flush({ errorMessage: 'The account is locked out' }, { status: 401, statusText: 'Unauthorized' });
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.querySelector('[role=alert]')?.textContent).toBe('The account is locked out');
  });

  it('goes to the Login page when nobody entered a password before', async () => {
    await harness.navigateByUrl('/authentication/twostepverification?provider=Email&email=anna@example.com');
    await harness.fixture.whenStable();

    expect(url()).toBe('/authentication/login?returnUrl=%2F');
  });
});
