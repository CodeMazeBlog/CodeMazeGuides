import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { App } from '../../app';
import { appConfig } from '../../app.config';

const roleClaim = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

const storeToken = (role: string | string[], expiresInMinutes = 5) => {
  const payload = { [roleClaim]: role, exp: Math.floor(Date.now() / 1000) + expiresInMinutes * 60 };
  localStorage.setItem('token', `header.${btoa(JSON.stringify(payload))}.signature`);
};

describe('Guards and the authentication state', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
  });

  const urlAfter = async (url: string) => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);

    return TestBed.inject(Router).url;
  };

  it('sends a user without a token to the Login page', async () => {
    expect(await urlAfter('/company/companies')).toBe('/authentication/login?returnUrl=%2Fcompany%2Fcompanies');
  });

  it('sends a user with an expired token to the Login page', async () => {
    storeToken('Viewer', -1);
    expect(await urlAfter('/company/companies')).toBe('/authentication/login?returnUrl=%2Fcompany%2Fcompanies');
  });

  it('lets a logged-in user see the companies and sends the token to the API', async () => {
    storeToken('Viewer');
    expect(await urlAfter('/company/companies')).toBe('/company/companies');

    const request = TestBed.inject(HttpTestingController).expectOne('https://localhost:5001/api/companies');
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${localStorage.getItem('token')}`);
  });

  it('asks a user without a token to log in before the Privacy page', async () => {
    expect(await urlAfter('/privacy')).toBe('/authentication/login?returnUrl=%2Fprivacy');
  });

  it('sends a Viewer to the Forbidden page', async () => {
    storeToken('Viewer');
    expect(await urlAfter('/privacy')).toBe('/forbidden?returnUrl=%2Fprivacy');
  });

  it('lets an Administrator see the Privacy page', async () => {
    storeToken('Administrator');
    expect(await urlAfter('/privacy')).toBe('/privacy');
  });

  it('lets an Administrator with a second role see the Privacy page', async () => {
    storeToken(['Viewer', 'Administrator']);
    expect(await urlAfter('/privacy')).toBe('/privacy');
  });

  it.each([[5, 'Logout'], [-1, 'Login']])('refreshes the page with a token that expires in %i minutes: %s', async (minutes, text) => {
    storeToken('Viewer', minutes);
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('nav ul:last-child').textContent).toContain(text);
  });
});
