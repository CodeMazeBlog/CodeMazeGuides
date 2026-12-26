import { TestBed } from '@angular/core/testing';

import { appConfig } from '../app.config';
import { AuthenticationService } from '../shared/services/authentication.service';
import { Menu } from './menu';

describe('Menu', () => {
  it('shows Login and Register, or Logout after a login', async () => {
    TestBed.configureTestingModule({ providers: appConfig.providers });
    const fixture = TestBed.createComponent(Menu);
    const page = fixture.nativeElement as HTMLElement;
    const lastList = () => [...page.querySelectorAll('ul:last-child li')].map(li => li.textContent?.trim());
    await fixture.whenStable();
    expect(lastList()).toEqual(['Login', 'Register']);

    localStorage.setItem('token', 'the token');
    TestBed.inject(AuthenticationService).sendAuthStateChangeNotification(true);
    await fixture.whenStable();
    expect(lastList()).toEqual(['Logout']);

    page.querySelector<HTMLButtonElement>('ul:last-child button')!.click();
    await fixture.whenStable();
    expect(lastList()).toEqual(['Login', 'Register']);
    expect(localStorage.getItem('token')).toBeNull();
  });
});
