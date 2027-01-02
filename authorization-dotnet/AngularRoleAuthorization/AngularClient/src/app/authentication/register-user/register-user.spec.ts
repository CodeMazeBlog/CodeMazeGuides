import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { appConfig } from '../../app.config';
import { RegisterUser } from './register-user';

describe('RegisterUser', () => {
  let fixture: ComponentFixture<RegisterUser>;
  let page: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    fixture = TestBed.createComponent(RegisterUser);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  const type = async (id: string, value: string) => {
    const input = page.querySelector<HTMLInputElement>(`#${id}`)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
    input.dispatchEvent(new Event('blur'));
    await fixture.whenStable();
  };
  const messages = () => [...page.querySelectorAll('em')].map(em => em.textContent);
  const button = () => page.querySelector<HTMLButtonElement>('button[type=submit]')!;

  it('shows the validation messages and keeps the button disabled', async () => {
    await type('email', '');
    await type('password', '');
    expect(messages()).toEqual(['Email is required', 'Password is required']);

    await type('email', 'anna');
    expect(messages()).toEqual(['Please provide a valid email', 'Password is required']);
    expect(button().disabled).toBe(true);
  });

  it('asks for the confirmation and compares it with the password', async () => {
    await type('email', 'anna@example.com');
    await type('password', 'Passw0rd!');
    await type('confirm', '');
    expect(messages()).toEqual(['Confirmation is required']);
    expect(button().disabled).toBe(true);

    await type('confirm', 'something else');
    expect(messages()).toEqual(['Passwords must match']);

    await type('confirm', 'Passw0rd!');
    expect(messages()).toEqual([]);
    expect(button().disabled).toBe(false);
  });

  it('compares again when the password changes after the confirmation', async () => {
    await type('email', 'anna@example.com');
    await type('password', 'Passw0rd!');
    await type('confirm', 'Passw0rd!');
    await type('password', 'An0ther!pass');

    expect(messages()).toEqual(['Passwords must match']);
    expect(button().disabled).toBe(true);
  });

  it('sends the new user to the API', async () => {
    await type('firstName', 'Anna');
    await type('lastName', 'Bosh');
    await type('email', 'anna@example.com');
    await type('password', 'Passw0rd!');
    await type('confirm', 'Passw0rd!');
    button().click();

    const request = TestBed.inject(HttpTestingController)
      .expectOne(req => req.url.endsWith('/api/accounts/registration'));
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      firstName: 'Anna',
      lastName: 'Bosh',
      email: 'anna@example.com',
      password: 'Passw0rd!',
      confirmPassword: 'Passw0rd!'
    });
  });
});
