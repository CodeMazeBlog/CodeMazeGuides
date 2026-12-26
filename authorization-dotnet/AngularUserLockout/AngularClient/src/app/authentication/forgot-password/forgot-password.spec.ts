import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { appConfig } from '../../app.config';
import { ForgotPassword } from './forgot-password';

describe('ForgotPassword', () => {
  it('sends only the email and shows a message that is true for every address', async () => {
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    const fixture = TestBed.createComponent(ForgotPassword);
    fixture.detectChanges();

    fixture.componentInstance.forgotPassword({ email: 'anna@example.com' });
    const request = TestBed.inject(HttpTestingController).expectOne(req => req.url.endsWith('/api/accounts/forgotpassword'));
    expect(request.request.body).toEqual({ email: 'anna@example.com' });
    request.flush(null);
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('.alert-success').textContent)
      .toBe('If the account exists, the link has been sent, please check your email to reset your password.');
  });
});
