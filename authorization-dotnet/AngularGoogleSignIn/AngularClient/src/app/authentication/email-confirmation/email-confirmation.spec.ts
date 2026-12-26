import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RouterTestingHarness } from '@angular/router/testing';

import { appConfig } from '../../app.config';

describe('EmailConfirmation', () => {
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/authentication/emailconfirmation?token=CfDJ8%2Ba%2Fb%3D%3D&email=anna%2Btest@example.com');
  });

  const alert = () => harness.routeNativeElement!.querySelector('[role=alert]')?.textContent?.trim();

  it('sends the token and the email with every special character', async () => {
    const request = TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith('/api/accounts/emailconfirmation'));
    const sent = new URL(request.request.urlWithParams);

    expect(sent.search).not.toContain('+');
    expect(sent.searchParams.get('token')).toBe('CfDJ8+a/b==');
    expect(sent.searchParams.get('email')).toBe('anna+test@example.com');

    request.flush(null);
    await harness.fixture.whenStable();
    expect(alert()).toBe('Your email has been successfully confirmed. Please click here to log in.');
  });

  it('shows the message of the API for a wrong link', async () => {
    TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith('/api/accounts/emailconfirmation'))
      .flush('Invalid Email Confirmation Request', { status: 400, statusText: 'Bad Request' });
    await harness.fixture.whenStable();

    expect(alert()).toBe('Invalid Email Confirmation Request');
  });
});
