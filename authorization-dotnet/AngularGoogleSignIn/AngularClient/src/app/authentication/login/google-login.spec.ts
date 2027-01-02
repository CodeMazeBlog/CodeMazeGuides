import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { SocialAuthService, SocialUser } from '@abacritt/angularx-social-login';
import { NEVER, Subject } from 'rxjs';

import { appConfig } from '../../app.config';
import { Menu } from '../../menu/menu';

describe('Login with Google', () => {
  const anna = { provider: 'GOOGLE', idToken: 'the id token', email: 'anna@example.com' } as SocialUser;
  let google: { authState: Subject<SocialUser | null>; initState: typeof NEVER; signOut: () => Promise<void> };
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    google = {
      authState: new Subject(),
      initState: NEVER,
      signOut: vi.fn(async () => google.authState.next(null))
    };
    TestBed.configureTestingModule({
      providers: [...appConfig.providers, provideHttpClientTesting(), { provide: SocialAuthService, useValue: google }]
    });
    harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/authentication/login');
  });

  const requests = () => TestBed.inject(HttpTestingController).match(req => req.url.endsWith('/api/accounts/externallogin'));
  const success = { isAuthSuccessful: true, token: 'the token' };

  it('sends the provider and the id token to the API and stores our own token', async () => {
    google.authState.next(anna);
    const [request] = requests();
    expect(request.request.body).toEqual({ provider: 'GOOGLE', idToken: 'the id token' });

    request.flush(success);
    await harness.fixture.whenStable();

    expect(localStorage.getItem('token')).toBe('the token');
    expect(TestBed.inject(Router).url).toBe('/home');
  });

  it('sends one request for each sign-in, also on a second visit to the Login page', async () => {
    google.authState.next(anna);
    requests()[0].flush(success);
    await harness.fixture.whenStable();
    await harness.navigateByUrl('/authentication/login');

    google.authState.next(anna);
    expect(requests().length).toBe(1);
  });

  it('shows the message of the API and signs out from Google', async () => {
    google.authState.next(anna);
    requests()[0].flush('Invalid External Authentication.', { status: 400, statusText: 'Bad Request' });
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.querySelector('[role=alert]')?.textContent).toBe('Invalid External Authentication.');
    expect(google.signOut).toHaveBeenCalledOnce();
    expect(requests().length).toBe(0);
  });

  it('opens the second step when the account needs it', async () => {
    google.authState.next(anna);
    requests()[0].flush({ is2StepVerificationRequired: true, provider: 'Email', loginToken: 'the login token', token: null });
    await harness.fixture.whenStable();

    expect(TestBed.inject(Router).url)
      .toBe('/authentication/twostepverification?returnUrl=%2F&provider=Email&email=anna@example.com');
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('signs out from Google with the logout only when the user came from Google', () => {
    const menu = TestBed.createComponent(Menu).componentInstance;
    menu.logout();
    expect(google.signOut).not.toHaveBeenCalled();

    google.authState.next(anna);
    menu.logout();
    menu.logout();
    expect(google.signOut).toHaveBeenCalledOnce();
  });
});
