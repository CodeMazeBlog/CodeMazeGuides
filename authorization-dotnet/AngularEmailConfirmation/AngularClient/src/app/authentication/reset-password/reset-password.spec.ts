import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RouterTestingHarness } from '@angular/router/testing';

import { appConfig } from '../../app.config';
import { ResetPassword } from './reset-password';

describe('ResetPassword', () => {
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
  });

  const submit = () => {
    const page = harness.routeDebugElement!.componentInstance as ResetPassword;
    page.resetPassword({ password: 'New_Pass', confirm: 'New_Pass' });

    return TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith('/api/accounts/resetpassword'));
  };
  const alert = () => harness.routeNativeElement!.querySelector('[role=alert]')?.textContent?.trim();

  it('sends the token and the email from the link', async () => {
    await harness.navigateByUrl('/authentication/resetpassword?token=CfDJ8%2Ba%2Fb%3D%3D&email=anna%2Btest@example.com');

    const request = submit();
    expect(request.request.body).toEqual({
      password: 'New_Pass',
      confirmPassword: 'New_Pass',
      token: 'CfDJ8+a/b==',
      email: 'anna+test@example.com'
    });
    request.flush(null);
    await harness.fixture.whenStable();

    expect(alert()).toBe('Your password has been reset. Please click here to log in.');
  });

  it('shows the errors of the API', async () => {
    await harness.navigateByUrl('/authentication/resetpassword?token=old&email=anna@example.com');

    submit().flush({ errors: ['Invalid token.'] }, { status: 400, statusText: 'Bad Request' });
    await harness.fixture.whenStable();

    expect(alert()).toBe('Invalid token.');
  });
});
